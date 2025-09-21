CREATE TABLE [dbo].[Registrations] (
    [Id]         INT           IDENTITY (1, 1) NOT NULL,
    [EventId]    INT           NOT NULL,
    [Name]       NVARCHAR (50) NOT NULL,
    [TotalSeats] INT           NOT NULL,
    CONSTRAINT [PK_Registrations] PRIMARY KEY CLUSTERED ([Id] ASC)
);

