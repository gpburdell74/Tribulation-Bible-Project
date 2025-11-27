CREATE TABLE [BibleSectionBooks]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[BibleSectionId] [int] NOT NULL,
	[BookId] [int] NOT NULL,
	[OrdinalIndex] [int] NOT NULL,
	CONSTRAINT [PK_BibleSectionBooks] PRIMARY KEY
	(
		[Id] ASC
	)
)
