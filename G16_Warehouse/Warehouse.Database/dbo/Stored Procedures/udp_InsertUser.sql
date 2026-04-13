create procedure udp_InsertUser
@EmployeeId int output, @Username varchar (40), @Password varbinary (256)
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
        if @EmployeeId is not null
           and not exists (select 1
                           from   dbo.Employees
                           where  EmployeeId = @EmployeeId
                                  and IsDeleted = 0)
            begin
                raiserror ('Employee with this EmployeeId does not exist.', 16, 1);
                return -1;
            end
        if exists (select 1
                   from   dbo.Users
                   where  Username = @Username
                          and IsDeleted = 0)
            begin
                raiserror ('Username already exists.', 16, 1);
                return 1;
            end
        insert  into dbo.Users (EmployeeId, Username, Password)
        values                (@EmployeeId, @Username, @Password);
    end try
    begin catch
        throw;
    end catch
end