create procedure udp_DeleteLegalCustomer
@LegalCustomerId int
as
begin
    set nocount on;
    begin try
        if @LegalCustomerId is null
           or @LegalCustomerId <= 0
            begin
                raiserror ('CustomerId must be a positive integer.', 16, 1);
                return 1;
            end
        if not exists (select 1
                       from   LegalCustomers
                       where  CustomerId = @LegalCustomerId)
            begin
                raiserror ('Legal customer not found.', 16, 1);
                return -1;
            end
        begin transaction;
        delete LegalCustomers
        where  CustomerId = @LegalCustomerId;
        commit transaction;
        return 0;
    end try
    begin catch
        if @@trancount > 0
            rollback;
        throw;
    end catch
end