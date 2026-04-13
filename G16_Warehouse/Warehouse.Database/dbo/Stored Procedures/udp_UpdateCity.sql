create procedure udp_UpdateCity
@CityId int, @RegionId int, @Name varchar (20)
as
begin
    set nocount on;
    begin try
        if exists (select 1
                   from   Cities
                   where  Name = @Name
                          and RegionId = @RegionId
                          and CityId != @CityId
                          and IsDeleted = 0)
            begin
                raiserror ('City with this Name already exists in this Region.', 16, 1);
                return 1;
            end
        if @CityId is null
           or @CityId <= 0
            begin
                raiserror ('CityId must be a positive integer.', 16, 1);
                return 1;
            end
        if @RegionId is null
           or @RegionId <= 0
            begin
                raiserror ('RegionId must be a positive integer.', 16, 1);
                return 1;
            end
        if @Name is null
           or ltrim(rtrim(@Name)) = ''
            begin
                raiserror ('City name cannot be empty.', 16, 1);
                return 1;
            end
        if not exists (select 1
                       from   Regions
                       where  RegionId = @RegionId
                              and IsDeleted = 0)
            begin
                raiserror ('Region does not exist.', 16, 1);
                return -1;
            end
        begin transaction;
        update Cities
        set    RegionId   = @RegionId,
               [Name]     = ltrim(rtrim(@Name)),
               UpdateDate = getdate()
        where  CityId = @CityId
               and IsDeleted = 0;
        if @@rowcount = 0
            begin
                raiserror ('City not found.', 16, 1);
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