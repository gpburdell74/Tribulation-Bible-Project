CREATE TABLE [CommentaryEntryVerses]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CommentaryEntryId] [int] NOT NULL,
	[VerseId] [int] NOT NULL,
	[OrdinalIndex] [int] NOT NULL,
	CONSTRAINT [PK_CommentaryEntryVerses] PRIMARY KEY 
	(
		[Id] ASC
	)
) 
