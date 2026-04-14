create procedure udp_DeleteStorage
@StorageId int
as
begin
    set nocount on;
    begin try
        if @StorageId is null
           or @StorageId <= 0
            begin
                raiserror ('StorageId must be a positive integer.', 16, 1);
                return 1;
            end
        begin transaction;
        if exists (select 1
                   from   ContractDetails
                   join Storages on ContractDetails.StorageId = Storages.StorageId
                   where  Storages.StorageId = @StorageId and Storages.IsDeleted = 0)
            begin;
                throw 50006, 'Storage is linked to one or more contract details and cannot be deleted.', 1;
            end
        update Storages
        set    IsDeleted  = 1,
               UpdateDate = getdate()
        where  StorageId = @StorageId
               and IsDeleted = 0;
        if @@rowcount = 0
            begin
                raiserror ('Storage not found.', 16, 1);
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