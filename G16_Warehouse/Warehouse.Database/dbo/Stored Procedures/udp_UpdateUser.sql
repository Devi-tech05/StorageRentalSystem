create procedure udp_UpdateUser
@EmployeeId int, @Username varchar (40), @Password varbinary (256)
as
begin
    set nocount on;
    begin try
        if @EmployeeId is null
            begin
                raiserror ('EmployeeId cannot be null.', 16, 1);
                return 1;
            end
        if @Username is null
           or ltrim(rtrim(@Username)) = ''
            begin
                raiserror ('Username cannot be empty.', 16, 1);
                return 1;
            end
        if @Password is null
            begin
                raiserror ('Password cannot be null.', 16, 1);
                return 1;
            end
        if not exists (select 1
                       from   dbo.Users
                       where  EmployeeId = @EmployeeId)
            begin
                raiserror ('User not found.', 16, 1);
                return -1;
            end
        if exists (select 1
                   from   dbo.Users
                   where  Username = @Username
                          and EmployeeId <> @EmployeeId
                          and IsDeleted = 0)
            begin
                raiserror ('Username already exists.', 16, 1);
                return 1;
            end
        update dbo.Users
        set    Username   = @Username,
               Password   = @Password,
               UpdateDate = getdate()
        where  EmployeeId = @EmployeeId;
    end try
    begin catch
        throw;
    end catch
end