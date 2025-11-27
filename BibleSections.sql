CREATE TABLE [BibleSections]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[SectionName] [nvarchar](100) NULL,
	CONSTRAINT [PK_BibleSections] PRIMARY KEY 
	(
		[Id] ASC
	)
) 

