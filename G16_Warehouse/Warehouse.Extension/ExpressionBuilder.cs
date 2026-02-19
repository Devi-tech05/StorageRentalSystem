using System.Linq.Expressions;
using Dapper;
using Warehouse.Extension.Attributes;

namespace Warehouse.Extension;

public static class ExpressionBuilder
{
    public static (string whereQuery, DynamicParameters parameters) Build<T>(Expression<Func<T, bool>> expression)
    {
        var dynamicParameters = new DynamicParameters();
        var whereClause = VisitExpression(expression.Body, dynamicParameters);

        return (whereClause, dynamicParameters);
    }

    private static string VisitExpression(Expression expressionNode, DynamicParameters dynamicParameters)
    {
        return expressionNode switch
        {
            BinaryExpression binaryExpression =>
                VisitBinaryExpression(binaryExpression, dynamicParameters),

            MemberExpression memberExpression =>
                VisitMemberExpression(memberExpression, dynamicParameters),

            ConstantExpression constantExpression =>
                VisitConstantExpression(constantExpression.Value, dynamicParameters),

            NewExpression newExpression =>
                VisitConstantExpression(EvaluateExpression(newExpression), dynamicParameters),

            MemberInitExpression memberInitExpression =>
                VisitConstantExpression(EvaluateExpression(memberInitExpression), dynamicParameters),

            UnaryExpression unaryExpression
                when unaryExpression.NodeType == ExpressionType.Convert =>
                VisitExpression(unaryExpression.Operand, dynamicParameters),

            UnaryExpression unaryExpression
                when unaryExpression.NodeType == ExpressionType.Not =>
                $"(NOT {VisitExpression(unaryExpression.Operand, dynamicParameters)})",

            _ => throw new NotSupportedException(
                $"Unsupported expression type: {expressionNode.NodeType}")
        };
    }

    private static string VisitBinaryExpression(BinaryExpression binaryExpression, DynamicParameters dynamicParameters)
    {
        if (binaryExpression.NodeType is ExpressionType.AndAlso /*&&*/ or ExpressionType.OrElse /*||*/)
        {
            var sqlOperator = binaryExpression.NodeType == ExpressionType.AndAlso
                ? "AND"
                : "OR";

            var leftSql = VisitExpression(binaryExpression.Left, dynamicParameters);
            var rightSql = VisitExpression(binaryExpression.Right, dynamicParameters);

            return $"({leftSql} {sqlOperator} {rightSql})";
        }

        if (IsNullConstant(binaryExpression.Right) &&
            binaryExpression.NodeType is ExpressionType.Equal or ExpressionType.NotEqual)
        {
            var leftSql = VisitExpression(binaryExpression.Left, dynamicParameters);

            return $"{leftSql} {(binaryExpression.NodeType == ExpressionType.Equal ? "IS" : "IS NOT")} NULL";
        }

        var leftSideSql = VisitExpression(binaryExpression.Left, dynamicParameters);
        var rightSideSql = VisitExpression(binaryExpression.Right, dynamicParameters);

        var comparisonOperator = 
            binaryExpression.NodeType switch
        {
            ExpressionType.Equal => "=",
            ExpressionType.NotEqual => "<>",
            ExpressionType.GreaterThan => ">",
            ExpressionType.GreaterThanOrEqual => ">=",
            ExpressionType.LessThan => "<",
            ExpressionType.LessThanOrEqual => "<=",
            _ => throw new NotSupportedException(
                $"Unsupported binary operator: {binaryExpression.NodeType}")
        };

        return $"({leftSideSql} {comparisonOperator} {rightSideSql})";
    }

    private static bool IsNullConstant(Expression expression) =>
        expression is ConstantExpression constant && constant.Value is null;

    private static string VisitMemberExpression(MemberExpression memberExpression, DynamicParameters dynamicParameters)
    {
        if (memberExpression.Expression is ParameterExpression) 
        {
            var colAttr = memberExpression.Member
                .GetCustomAttributes(typeof(DbColumnAttribute), inherit: true)
                .FirstOrDefault() as DbColumnAttribute;

            var colName = colAttr?.ColumnName ?? memberExpression.Member.Name;
            return $"[{colName}]";
        }

        var evaluatedValue = EvaluateExpression(memberExpression); //Program+<>c__DisplayClass0_0
        return VisitConstantExpression(evaluatedValue, dynamicParameters);
    }

    private static string VisitConstantExpression(object? value, DynamicParameters dynamicParameters)
    {
        var parameterName = "@p" + dynamicParameters.ParameterNames.Count();
        dynamicParameters.Add(parameterName, value);

        return parameterName;
    }

    private static object? EvaluateExpression(Expression expression)
    {
        var lambda = Expression.Lambda(expression);
        return lambda.Compile().DynamicInvoke();
    }
}
