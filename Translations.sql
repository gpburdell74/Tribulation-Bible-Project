CREATE TABLE [Translations]
(
	[TranslationId] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](25) NOT NULL,
	[Description] [nvarchar](150) NULL,
	[Source] [nvarchar](100) NULL,
	[PrimaryAuthor] [nvarchar](75) NULL,
	CONSTRAINT [PK_TranslationId] PRIMARY KEY 
	(
		[TranslationId] ASC
	)
)
