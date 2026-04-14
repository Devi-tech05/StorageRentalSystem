create procedure udp_DeleteCustomer
@CustomerId int
as
begin
    set nocount on;
    begin try
        if @CustomerId is null
           or @CustomerId <= 0
            begin
                raiserror ('CustomerId must be a positive integer.', 16, 1);
                return 1;
            end
        begin transaction;
        if exists (select 1
                   from   Contracts
                   join   Customers on Contracts.CustomerId = Customers.CustomerId
                   where  Customers.CustomerId = @CustomerId)
            begin;
                throw 50002, 'Customer is referenced in table A and cannot be deleted.', 1;
            end
        update Customers
        set    IsDeleted  = 1,
               UpdateDate = getdate()
        where  CustomerId = @CustomerId
               and IsDeleted = 0;
        if @@rowcount = 0
            begin
                raiserror ('Customer not found.', 16, 1);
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