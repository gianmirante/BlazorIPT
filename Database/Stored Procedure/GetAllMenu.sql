CREATE PROCEDURE [dbo].[GetAllMenu]
AS
BEGIN
    SELECT [Id], [Code], [Name], [Price]
    FROM [dbo].[Menu]
    ORDER BY [Code];
END
