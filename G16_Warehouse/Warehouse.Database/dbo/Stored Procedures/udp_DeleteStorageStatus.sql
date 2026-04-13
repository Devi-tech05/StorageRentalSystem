create procedure udp_DeleteStorageStatus
@StorageStatusId int
as
begin
    set nocount on;
    begin try
        if @StorageStatusId is null
           or @StorageStatusId <= 0
            begin
                raiserror ('StorageStatusId must be a positive integer.', 16, 1);
                return 1;
            end
        begin transaction;
        update StorageStatuses
        set    IsDeleted  = 1,
               UpdateDate = getdate()
        where  StorageStatusId = @StorageStatusId
               and IsDeleted = 0;
        if @@rowcount = 0
            begin
                raiserror ('Storage status not found.', 16, 1);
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