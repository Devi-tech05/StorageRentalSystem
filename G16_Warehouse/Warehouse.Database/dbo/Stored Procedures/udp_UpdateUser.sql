create procedure udp_UpdateUser
    @UserId int,
    @Username varchar(40),
    @Password varbinary(256)
    as
begin
    set nocount on;

begin try
if @UserId is null
            raiserror('UserId cannot be null.', 16, 1);

        if @Username is null or ltrim(rtrim(@Username)) = ''
            raiserror('Username cannot be empty.', 16, 1);

        if @Password is null
            raiserror('Password cannot be null.', 16, 1);

        if not exists (
            select 1
            from dbo.Users
            where UserId = @UserId
        )
            raiserror('User not found.', 16, 1);

        if exists (
            select 1
            from dbo.Users
            where Username = @Username
              and UserId <> @UserId
              and IsDeleted = 0
        )
            raiserror('Username already exists.', 16, 1);

update dbo.Users
set Username = @Username,
    Password = @Password,
    UpdateDate = getdate()
where UserId = @UserId;
end try
begin catch
throw;
end catch
end