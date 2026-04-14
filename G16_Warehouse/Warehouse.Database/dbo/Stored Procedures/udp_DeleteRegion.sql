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
        if exists (select 1
                   from   Cities
                   join Regions on Cities.RegionId = Regions.RegionId
                   where  Regions.RegionId = @RegionId and Cities.IsDeleted = 0)
            begin;
                throw 50004, 'Region has cities linked to it and cannot be deleted.', 1;
            end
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