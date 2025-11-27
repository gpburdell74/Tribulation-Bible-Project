CREATE TABLE [Commentaries]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
	[Author] [nvarchar](100) NULL,
	[Source] [nvarchar](100) NULL,
	[EstimatedYear] [int] NULL,
	CONSTRAINT [PK_Commentaries] PRIMARY KEY 
	(
		[Id] ASC
	)
) 



