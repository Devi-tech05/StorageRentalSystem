create procedure udp_UserLogin
@Username varchar (50), @Password varchar (30)
as
begin
    set nocount on;
    if @Username is null
       or ltrim(rtrim(@Username)) = ''
        begin
            raiserror ('Username cannot be empty.', 16, 1);
            return 1;
        end
    if @Password is null
       or datalength(@Password) = 0
        begin
            raiserror ('PasswordHash cannot be empty.', 16, 1);
            return 1;
        end
    select u.EmployeeId,
           u.Username
    from   Users as u
    where  u.Username = @Username
           and u.Password = HASHBYTES('SHA2_256', @Password)
           and u.IsDeleted = 0;
    return 0;
end