create procedure udp_GetProducts
as
begin
    set nocount on;

    select p.*,
           c.CategoryName
    from Products p
    join Categories c on c.CategoryId = p.CategoryId
    where p.IsDeleted = 0
      and c.IsDeleted = 0;
end