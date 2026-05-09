CREATE PROCEDURE [dbo].[DeleteMenu]
    @Id INT
AS
BEGIN
    DELETE FROM [dbo].[Menu]
    WHERE [Id] = @Id;
END
