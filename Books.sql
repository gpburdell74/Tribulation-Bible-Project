CREATE TABLE [Books]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[TestamentId] [int] NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
	[Description] [nvarchar](100) NULL,
	[Author] [nvarchar](100) NULL,
	[OrdinalIndex] [int] NOT NULL,
	CONSTRAINT [PK_Books] PRIMARY KEY 
	(
		[Id] ASC
	)
) 
