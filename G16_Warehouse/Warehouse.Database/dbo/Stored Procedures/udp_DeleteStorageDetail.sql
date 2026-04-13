create procedure udp_DeleteStorageDetail
@StorageDetailId int
as
begin
    set nocount on;
    begin try
        if @StorageDetailId is null
           or @StorageDetailId <= 0
            begin
                raiserror ('StorageDetailId must be a positive integer.', 16, 1);
                return 1;
            end
        if not exists (select 1
                       from   StorageDetails
                       where  StorageDetailId = @StorageDetailId)
            begin
                raiserror ('Storage detail not found.', 16, 1);
                return -1;
            end
        begin transaction;
        delete StorageDetails
        where  StorageDetailId = @StorageDetailId;
        commit transaction;
        return 0;
    end try
    begin catch
        if @@trancount > 0
            rollback;
        throw;
    end catch
end