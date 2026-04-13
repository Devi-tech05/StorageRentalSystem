create procedure udp_InsertStorage
@Status int, @CityId int, @Name varchar (20), @Description nvarchar (max), @Capacity float, @Address nvarchar (250), @Price money, @StorageId int output
as
begin
    set nocount on;
    if exists (select 1
               from   Storages
               where  Name = @Name
                      and IsDeleted = 0)
        begin
            raiserror ('Storage with this Name already exists.', 16, 1);
            return 1;
        end
    if exists (select 1
               from   Storages
               where  Address = @Address
                      and IsDeleted = 0)
        begin
            raiserror ('Storage with this Address already exists.', 16, 1);
            return 1;
        end
    begin try
        if @Status is null
           or @Status <= 0
            begin
                raiserror ('Status must be a positive integer.', 16, 1);
                return 1;
            end
        if @CityId is null
           or @CityId <= 0
            begin
                raiserror ('CityId must be a positive integer.', 16, 1);
                return 1;
            end
        if @Name is null
           or ltrim(rtrim(@Name)) = ''
            begin
                raiserror ('Storage name cannot be empty.', 16, 1);
                return 1;
            end
        if @Capacity is null
           or @Capacity < 0
            begin
                raiserror ('Capacity must be >= 0.', 16, 1);
                return 1;
            end
        if @Price is null
           or @Price < 0
            begin
                raiserror ('Price must be >= 0.', 16, 1);
                return 1;
            end
        if not exists (select 1
                       from   StorageStatuses
                       where  StorageStatusId = @Status
                              and IsDeleted = 0)
            begin
                raiserror ('Storage status not found.', 16, 1);
                return -1;
            end
        if not exists (select 1
                       from   Cities
                       where  CityId = @CityId
                              and IsDeleted = 0)
            begin
                raiserror ('City not found.', 16, 1);
                return -1;
            end
        begin transaction;
        insert  into Storages ([Status], CityId, [Name], [Description], Capacity, [Address], Price)
        values               (@Status, @CityId, ltrim(rtrim(@Name)), @Description, @Capacity, @Address, @Price);
        set @StorageId = scope_identity();
        commit transaction;
        return 0;
    end try
    begin catch
        if @@trancount > 0
            rollback;
        throw;
    end catch
end