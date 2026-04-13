create procedure udp_DeleteContractStatus
@ContractStatusId tinyint
as
begin
    set nocount on;
    begin try
        if @ContractStatusId is null
           or @ContractStatusId <= 0
            begin
                raiserror ('ContractStatusId must be a positive integer.', 16, 1);
                return 1;
            end
        begin transaction;
        update ContractStatuses
        set    IsDeleted  = 1,
               UpdateDate = getdate()
        where  ContractStatusId = @ContractStatusId
               and IsDeleted = 0;
        if @@rowcount = 0
            begin
                raiserror ('Contract status not found.', 16, 1);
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