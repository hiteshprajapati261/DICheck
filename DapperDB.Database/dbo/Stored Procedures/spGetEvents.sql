-- spGetEvents 4,10,'ID','ASC'
-- spGetEvents 0,10,'ID','ASC'
CREATE PROCEDURE [dbo].[spGetEvents]
    @PageNumber INT,
    @PageSize INT,
	@SortOrder VARCHAR(50),
	@SortColumn VARCHAR(50),
    @Search NVARCHAR(100) = NULL
AS
BEGIN
	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
    SET NOCOUNT OFF;

	DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

    SELECT E.[Id]
      ,E.[Title]
      ,E.[Description]
      ,E.[Venue]
      ,E.[StartDate]
      ,E.[EndData]
      ,E.[Price]
      ,E.[TotalCount]
      ,E.[CreatedDate]
	  ,(E.[TotalCount] - ISNULL((SELECT SUM(R.TotalSeats) FROM [dbo].[Registrations] R WHERE R.EventId = E.Id),0)) AS RemainingCount
	  ,COUNT(1) OVER () AS TotalCount
  FROM [dbo].[Events] E
  WHERE (@Search IS NULL OR E.Title  like '%' + @Search+ '%')     
  ORDER BY 
  CASE WHEN @SortColumn='Title' AND @SortOrder = 'ASC' THEN E.Title END ASC,
  CASE WHEN @SortColumn='Title' AND @SortOrder = 'DSC' THEN E.Title END DESC,
  CASE WHEN ISNULL(@SortColumn, '') = '' AND ISNULL(@SortOrder, '') = '' THEN Id 
	ELSE E.ID END DESC
  OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY  
END