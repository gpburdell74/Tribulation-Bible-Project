CREATE TABLE [CommentaryEntryText]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CommentaryEntryId] [int] NOT NULL,
	[OrdinalIndex] [int] NOT NULL,
	[Text] [nvarchar](1024) NULL,
	CONSTRAINT [PK_CommentaryEntryText] PRIMARY KEY 
	(
		[Id] ASC
	)
)
