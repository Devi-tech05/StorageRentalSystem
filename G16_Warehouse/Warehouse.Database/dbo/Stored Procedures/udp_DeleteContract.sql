create procedure udp_DeleteContract
@ContractId int
as
begin
    set nocount on;
    begin try
        if @ContractId is null
           or @ContractId <= 0
            begin
                raiserror ('ContractId must be a positive integer.', 16, 1);
                return 1;
            end
        if not exists (select 1
                       from   Contracts
                       where  ContractId = @ContractId)
            begin
                raiserror ('Contract not found.', 16, 1);
                return -1;
            end
        begin transaction;
        delete Contracts
        where  ContractId = @ContractId;
        commit transaction;
        return 0;
    end try
    begin catch
        if @@trancount > 0
            rollback;
        throw;
    end catch
end