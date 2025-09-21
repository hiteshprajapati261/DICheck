CREATE PROCEDURE [dbo].[spInsertUpdateEvent]
    @Id INT OUTPUT,
    @Title NVARCHAR(50),
    @Description NVARCHAR(250),
    @Venue NVARCHAR(50),
    @StartDate DATETIME,
    @EndData DATETIME,
    @Price DECIMAL(18,0),
    @TotalCount INT,
    @CreatedDate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF (@Id IS NULL OR @Id = 0)
    BEGIN        
        INSERT INTO Events (Title, Description, Venue, StartDate, EndData, Price, TotalCount, CreatedDate)
        VALUES (@Title, @Description, @Venue, @StartDate, @EndData, @Price, @TotalCount, @CreatedDate);

        SET @Id = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        UPDATE Events
        SET Title = @Title,
            Description = @Description,
            Venue = @Venue,
            StartDate = @StartDate,
            EndData = @EndData,
            Price = @Price,
            TotalCount = @TotalCount
        WHERE Id = @Id;
    END
END