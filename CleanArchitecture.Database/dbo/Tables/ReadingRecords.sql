CREATE TABLE [dbo].[ReadingRecords]
(
	[Id] INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    [BookId] INT NOT NULL,
    [Rating] INT NOT NULL,
    [Notes] NVARCHAR(2000) NULL,
    [FinishedAtUtc] DATETIME2 NOT NULL,
    [RecordCreatedAtUtc] DATETIME2 NOT NULL,
    [RecordUpdatedAtUtc] DATETIME2 NOT NULL
    CONSTRAINT [FK_ReadingRecords_Books] FOREIGN KEY ([BookId]) REFERENCES [Books]([Id]) ON DELETE CASCADE
)
