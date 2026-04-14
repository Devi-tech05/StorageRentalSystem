create procedure udp_DeleteCategory
@CategoryId int
as
begin
    set nocount on;
    begin try
        if @CategoryId is null
           or @CategoryId <= 0
            begin
                raiserror ('CategoryId must be a positive integer.', 16, 1);
                return -1;
            end
        begin transaction;
        if exists (select 1
                   from   Products
                   join Categories on Products.CategoryId = Categories.CategoryId
                   where  Categories.CategoryId = @CategoryId and Products.IsDeleted = 0)   
            begin;
                throw 50007, 'Category has products linked to it and cannot be deleted.', 1;
            end
        update Categories
        set    IsDeleted  = 1,
               UpdateDate = getdate()
        where  CategoryId = @CategoryId
               and IsDeleted = 0;
        if @@rowcount = 0
            begin
                raiserror ('Category not found.', 16, 1);
                return 1;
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