CREATE TABLE [CommentaryEntries]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CommentaryId] [int] NOT NULL,
	CONSTRAINT [PK_CommentaryEntries] PRIMARY KEY 
	(
		[Id] ASC
	)
) 
