CREATE TABLE [dbo].[Books]
(
	[Id] INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    [Title] NVARCHAR(300) NOT NULL,
    [Author] NVARCHAR(200) NULL,
    [PublishedYear] INT NULL,
    [Genre] TINYINT NOT NULL DEFAULT 0,
    [Status] TINYINT NOT NULL DEFAULT 0,
    [RecordCreatedAtUtc] DATETIME2 NOT NULL,
    [RecordUpdatedAtUtc] DATETIME2 NOT NULL
)
