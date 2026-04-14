create procedure udp_DeleteCity
@CityId int
as
begin
    set nocount on;
    begin try
        if @CityId is null
           or @CityId <= 0
            begin
                raiserror ('CityId must be a positive integer.', 16, 1);
                return 1;
            end
        begin transaction;
        if exists (select 1
                   from   Storages
                   join  Cities on Storages.CityId = Cities.CityId
                   where  Cities.CityId = @CityId and Storages.IsDeleted = 0)
            begin;
                throw 50005, 'City has storages linked to it and cannot be deleted.', 1;
            end
        update Cities
        set    IsDeleted  = 1,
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