CREATE PROCEDURE [dbo].[SearchMenu]
    @SearchTerm NVARCHAR(255)
AS
BEGIN
    SELECT [Id], [Code], [Name], [Price]
    FROM [dbo].[Menu]
    WHERE [Code] LIKE '%' + @SearchTerm + '%'
       OR [Name] LIKE '%' + @SearchTerm + '%'
    ORDER BY [Code];
END
