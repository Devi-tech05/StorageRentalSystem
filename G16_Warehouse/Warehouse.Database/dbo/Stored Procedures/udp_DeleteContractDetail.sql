create procedure udp_DeleteContractDetail
@ContractDetailId int
as
begin
    set nocount on;
    begin try
        if @ContractDetailId is null
           or @ContractDetailId <= 0
            begin
                raiserror ('ContractDetailId must be a positive integer.', 16, 1);
                return 1;
            end
        if not exists (select 1
                       from   ContractDetails
                       where  ContractDetailId = @ContractDetailId)
            begin
                raiserror ('Contract detail not found.', 16, 1);
                return -1;
            end
        begin transaction;
        delete ContractDetails
        where  ContractDetailId = @ContractDetailId;
        commit transaction;
        return 0;
    end try
    begin catch
        if @@trancount > 0
            rollback;
        throw;
    end catch
end