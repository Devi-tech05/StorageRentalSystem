-- Procedures

create procedure udp_InsertPermission
    @Name           varchar(30),
    @PermissionKey  smallint,
    @Description    varchar(max)
as
begin
    set nocount on; 

     -- Add necessary validations here.
    
    insert into Permissions(Name, PermissionKey, Description)
    values(@Name, @PermissionKey, @Description);

    return 0;
end