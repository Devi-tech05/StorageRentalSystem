create procedure udp_GetRoles
as
begin
    set nocount on;

    select *
    from Roles
    where IsDeleted = 0;
end