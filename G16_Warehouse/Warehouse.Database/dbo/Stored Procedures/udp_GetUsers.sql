create procedure udp_GetUsers
as
begin
    set nocount on;

    select *
    from Users
    where IsDeleted = 0;
end