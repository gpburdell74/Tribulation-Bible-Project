CREATE TABLE [Verses]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ChapterId] [int] NOT NULL,
	[Number] [int] NOT NULL,
	[RedLetter] [bit] NOT NULL,
	CONSTRAINT [PK_Verses] PRIMARY KEY  
	(
		[Id] ASC
	)
)
