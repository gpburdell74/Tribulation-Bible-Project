CREATE TABLE [VerseText]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[TranslationId] [int] NOT NULL,
	[VerseId] [int] NOT NULL,
	[VerseText] [nvarchar](4000) NOT NULL,
	CONSTRAINT [PK_VerseText] PRIMARY KEY
	(
		[Id] ASC
	)
)
