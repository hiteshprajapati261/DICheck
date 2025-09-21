CREATE TABLE [dbo].[Events] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [Title]       NVARCHAR (50)  NOT NULL,
    [Description] NVARCHAR (250) NOT NULL,
    [Venue]       NVARCHAR (50)  NOT NULL,
    [StartDate]   DATETIME       NOT NULL,
    [EndData]     DATETIME       NOT NULL,
    [Price]       DECIMAL (18)   NOT NULL,
    [TotalCount]  INT            NOT NULL,
    [CreatedDate] DATETIME       NOT NULL,
    CONSTRAINT [PK_Events] PRIMARY KEY CLUSTERED ([Id] ASC)
);

