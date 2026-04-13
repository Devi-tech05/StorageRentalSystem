CREATE PROCEDURE udp_GetUserRoles
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT RoleId FROM UserRoles WHERE UserId = @UserId
    RETURN 0;
END
