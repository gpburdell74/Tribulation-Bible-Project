CREATE TABLE [Chapters]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[BookId] [int] NOT NULL,
	[Number] [int] NOT NULL,
	[Description] [nvarchar](250) NULL,
	CONSTRAINT [PK_Chapters] PRIMARY KEY 
	(
		[Id] ASC
	)
) 
