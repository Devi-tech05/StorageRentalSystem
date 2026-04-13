create procedure udp_InsertLegalCustomer
@CustomerId int output, @Name nvarchar (30), @Address varchar (100)
as
begin
    set nocount on;
    begin try
        if @CustomerId is null
            begin
                raiserror ('CustomerId cannot be null.', 16, 1);
                return 1;
            end
        if @Name is null
           or ltrim(rtrim(@Name)) = ''
            begin
                raiserror ('Legal customer name cannot be empty.', 16, 1);
                return 1;
            end
        if @Address is null
           or ltrim(rtrim(@Address)) = ''
            begin
                raiserror ('Legal customer address cannot be empty.', 16, 1);
                return 1;
            end
        begin transaction;
        insert  into dbo.LegalCustomers (CustomerId, [Name], [Address])
        values                         (@CustomerId, @Name, @Address);
        commit transaction;
    end try
    begin catch
        if @@trancount > 0
            rollback;
        throw;
    end catch
end