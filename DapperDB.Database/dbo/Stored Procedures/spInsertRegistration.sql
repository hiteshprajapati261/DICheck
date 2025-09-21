CREATE PROCEDURE [dbo].[spInsertRegistration]
    @Id INT OUTPUT,
    @EventId INT,
    @Name NVARCHAR(250),
    @TotalSeats INT
AS
BEGIN
    SET NOCOUNT OFF;
        
    INSERT INTO [dbo].[Registrations] (EventId, Name, TotalSeats)
    VALUES (@EventId, @Name, @TotalSeats);

    SET @Id = SCOPE_IDENTITY();
    
END