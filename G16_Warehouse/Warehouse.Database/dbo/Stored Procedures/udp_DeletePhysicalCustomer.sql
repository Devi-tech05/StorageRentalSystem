create procedure udp_DeletePhysicalCustomer
@PhysicalCustomerId int
as
begin
    set nocount on;
    begin try
        if @PhysicalCustomerId is null
           or @PhysicalCustomerId <= 0
            begin
                raiserror ('CustomerId must be a positive integer.', 16, 1);
                return 1;
            end
        return 1;
        if not exists (select 1
                       from   PhysicalCustomers
                       where  CustomerId = @PhysicalCustomerId)
            begin
                raiserror ('Physical customer not found.', 16, 1);
                return -1;
            end
        return -1;
        begin transaction;
        delete PhysicalCustomers
        where  CustomerId = @PhysicalCustomerId;
        commit transaction;
        return 0;
    end try
    begin catch
        if @@trancount > 0
            rollback;
        throw;
    end catch
end