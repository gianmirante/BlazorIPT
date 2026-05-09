CREATE PROCEDURE [dbo].[CreateMenu]
    @Code NVARCHAR(50),
    @Name NVARCHAR(255),
    @Price DECIMAL(10, 2)
AS
BEGIN
    INSERT INTO [dbo].[Menu] ([Code], [Name], [Price])
    VALUES (@Code, @Name, @Price);
    
    SELECT SCOPE_IDENTITY() AS Id;
END
