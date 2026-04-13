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
    end catch
end