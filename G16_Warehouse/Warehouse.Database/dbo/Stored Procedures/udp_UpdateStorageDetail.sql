create procedure udp_UpdateStorageDetail
@StorageDetailId int, @ContractDetailId int, @ProductId int, @Quantity int
as
begin
    set nocount on;
    if @StorageDetailId is null
       or @StorageDetailId <= 0
        begin
            raiserror ('StorageDetailId must be a positive integer.', 16, 1);
            return 1;
        end
    if @Quantity is null
       or @Quantity < 0
        begin
            raiserror ('Quantity must be greater than or equal to 0.', 16, 1);
            return 1;
        end
    if not exists (select 1
                   from   ContractDetails
                   where  ContractDetailId = @ContractDetailId)
        begin
            raiserror ('Referenced ContractDetail does not exist.', 16, 1);
            return -1;
        end
    if not exists (select 1
                   from   Products
                   where  ProductId = @ProductId
                          and IsDeleted = 0)
        begin
            raiserror ('Referenced Product not found or is deleted.', 16, 1);
            return -1;
        end
    begin try
        begin transaction;
        update StorageDetails
        set    ContractDetailId = @ContractDetailId,
               ProductId        = @ProductId,
               Quantity         = @Quantity
        where  StorageDetailId = @StorageDetailId;
        if @@ROWCOUNT = 0
            begin
                raiserror ('StorageDetail record not found.', 16, 1);
            end
        commit transaction;
        return 0;
    end try
    begin catch
        if @@TRANCOUNT > 0
            rollback;
        throw;
    end catch
end