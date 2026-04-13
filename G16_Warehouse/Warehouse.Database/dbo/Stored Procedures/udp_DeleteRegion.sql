create procedure udp_DeleteRegion
@RegionId int
as
begin
    set nocount on;
    begin try
        if @RegionId is null
           or @RegionId <= 0
            begin
                raiserror ('RegionId must be a positive integer.', 16, 1);
                return 1;
            end
        begin transaction;
        update Regions
        set    IsDeleted  = 1,
               UpdateDate = getdate()
        where  RegionId = @RegionId
               and IsDeleted = 0;
        if @@rowcount = 0
            begin
                raiserror ('Region not found.', 16, 1);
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