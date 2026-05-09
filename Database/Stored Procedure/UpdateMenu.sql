CREATE PROCEDURE [dbo].[UpdateMenu]
    @Id INT,
    @Code NVARCHAR(50),
    @Name NVARCHAR(255),
    @Price DECIMAL(10, 2)
AS
BEGIN
    UPDATE [dbo].[Menu]
    SET [Code] = @Code,
        [Name] = @Name,
        [Price] = @Price
    WHERE [Id] = @Id;
END
