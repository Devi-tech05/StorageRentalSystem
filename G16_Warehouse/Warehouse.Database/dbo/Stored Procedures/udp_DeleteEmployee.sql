create procedure udp_DeleteEmployee
@EmployeeId int
as
begin
    set nocount on;
    begin try
        if @EmployeeId is null
           or @EmployeeId <= 0
            begin
                raiserror ('EmployeeId must be a positive integer.', 16, 1);
                return 1;
            end
        begin transaction;
        if exists (select 1
                   from   Contracts
                   join Employees on Contracts.EmployeeId = Employees.EmployeeId
                   where  Employees.EmployeeId = @EmployeeId)
            begin;
                throw 50003, 'Employee is assigned to one or more contracts and cannot be deleted.', 1;
            end

        update Employees
        set    IsDeleted  = 1,
               UpdateDate = getdate()
        where  EmployeeId = @EmployeeId
               and IsDeleted = 0;
        if @@rowcount = 0
            begin
                raiserror ('Employee not found.', 16, 1);
                return -1;
            end
        commit transaction;
        return 0;
    end try

    begin catch
        if @@trancount > 0
            rollback;
        throw;
    end 

    catch
end