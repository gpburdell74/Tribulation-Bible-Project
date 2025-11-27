BEGIN TRANSACTION;
DROP TABLE IF EXISTS "BibleSectionBooks";
CREATE TABLE "BibleSectionBooks" (
	"Id"	INTEGER NOT NULL UNIQUE,
	"BibleSectionId"	INTEGER NOT NULL,
	"BookId"	INTEGER NOT NULL,
	"OrdinalIndex"	INTEGER NOT NULL UNIQUE,
	CONSTRAINT "PK_BibleSectionBooks" PRIMARY KEY("Id" ASC AUTOINCREMENT)
);
DROP TABLE IF EXISTS "BibleSections";
CREATE TABLE "BibleSections" (
	"Id"	INTEGER NOT NULL UNIQUE,
	"SectionName"	TEXT NOT NULL,
	CONSTRAINT "PK_BibleSections" PRIMARY KEY("Id" ASC AUTOINCREMENT)
);
DROP TABLE IF EXISTS "Books";
CREATE TABLE "Books" (
	"Id"	INTEGER NOT NULL,
	"TestamentId"	INTEGER NOT NULL,
	"Name"	TEXT NOT NULL,
	"Description"	TEXT,
	"Author"	TEXT,
	"OrdinalIndex"	INTEGER NOT NULL,
	CONSTRAINT "PK_Books" PRIMARY KEY("Id" ASC AUTOINCREMENT)
);
DROP TABLE IF EXISTS "Chapters";
CREATE TABLE "Chapters" (
	"Id"	INTEGER NOT NULL UNIQUE,
	"BookId"	INTEGER NOT NULL,
	"Number"	INTEGER NOT NULL,
	"Description"	TEXT,
	CONSTRAINT "PK_Chapters" PRIMARY KEY("Id" ASC AUTOINCREMENT),
	CONSTRAINT "FK_Chapters_Books_Id" FOREIGN KEY("BookId") REFERENCES "Books"("Id")
);
DROP TABLE IF EXISTS "Commentaries";
CREATE TABLE "Commentaries" (
	"Id"	INTEGER NOT NULL UNIQUE,
	"Name"	TEXT NOT NULL,
	"Author"	TEXT,
	"Source"	TEXT,
	"EstimatedYear"	INTEGER,
	CONSTRAINT "PK_Commentaries" PRIMARY KEY("Id" ASC AUTOINCREMENT)
);
DROP TABLE IF EXISTS "CommentaryEntries";
CREATE TABLE "CommentaryEntries" (
	"Id"	INTEGER NOT NULL,
	"CommentaryId"	INTEGER NOT NULL,
	CONSTRAINT "PK_CommentaryEntries" PRIMARY KEY("Id" ASC AUTOINCREMENT)
);
DROP TABLE IF EXISTS "CommentaryEntryText";
CREATE TABLE "CommentaryEntryText" (
	"Id"	INTEGER NOT NULL UNIQUE,
	"CommentaryEntryId"	INTEGER NOT NULL,
	"OrdinalIndex"	INTEGER NOT NULL,
	"Text"	TEXT,
	CONSTRAINT "PK_CommentaryEntryText" PRIMARY KEY("Id" ASC AUTOINCREMENT)
);
DROP TABLE IF EXISTS "CommentaryEntryVerses";
CREATE TABLE "CommentaryEntryVerses" (
	"Id"	INTEGER NOT NULL,
	"CommentaryEntryId"	INTEGER NOT NULL,
	"VerseId"	INTEGER NOT NULL,
	"OrdinalIndex"	INTEGER NOT NULL,
	CONSTRAINT "PK_CommentaryEntryVerses" PRIMARY KEY("Id" ASC AUTOINCREMENT)
);
DROP TABLE IF EXISTS "Testaments";
CREATE TABLE "Testaments" (
	"Id"	INTEGER NOT NULL,
	"Name"	TEXT NOT NULL,
	CONSTRAINT "PK_Testaments" PRIMARY KEY("Id" ASC AUTOINCREMENT)
);
DROP TABLE IF EXISTS "Translations";
CREATE TABLE "Translations" (
	"Id"	INTEGER NOT NULL,
	"Name"	TEXT NOT NULL,
	"Description"	TEXT,
	"Source"	TEXT,
	"PrimaryAuthor"	TEXT,
	CONSTRAINT "PK_TranslationId" PRIMARY KEY("Id" ASC AUTOINCREMENT)
);
DROP TABLE IF EXISTS "VerseText";
CREATE TABLE "VerseText" (
	"Id"	INTEGER NOT NULL,
	"TranslationId"	INTEGER NOT NULL,
	"VerseId"	INTEGER NOT NULL,
	"VerseText"	TEXT NOT NULL,
	CONSTRAINT "PK_VerseText" PRIMARY KEY("Id" ASC AUTOINCREMENT)
);
DROP TABLE IF EXISTS "Verses";
CREATE TABLE "Verses" (
	"Id"	INTEGER NOT NULL,
	"ChapterId"	INTEGER NOT NULL,
	"Number"	INTEGER NOT NULL,
	"RedLetter"	INTEGER NOT NULL,
	CONSTRAINT "PK_Verses" PRIMARY KEY("Id" ASC AUTOINCREMENT)
);
INSERT INTO "Books" ("Id","TestamentId","Name","Description","Author","OrdinalIndex") VALUES (1,1,'Genesis',NULL,'Moses',1),
 (2,1,'Exodus',NULL,'Moses',2),
 (3,1,'Leviticus',NULL,'Moses',3),
 (4,1,'Numbers',NULL,'Moses',4),
 (5,1,'Deuteronomy',NULL,'Moses',5),
 (6,1,'Joshua',NULL,'Joshua',6),
 (7,1,'Judges',NULL,'Samuel',7),
 (8,1,'Ruth',NULL,'Samuel',8),
 (9,1,'1 Samuel',NULL,'Samuel, Gad, and Nathan',9),
 (10,1,'2 Samuel',NULL,'Samuel, Gad, and Nathan',10),
 (11,1,'1 Kings',NULL,'Jerehmiah',11),
 (12,1,'2 Kings',NULL,'Jerehmiah',12),
 (13,1,'1 Chronicles',NULL,'Ezra',13),
 (14,1,'2 Chronicles',NULL,'Ezra',14),
 (15,1,'Ezra',NULL,'Ezra',15),
 (16,1,'Nehemiah',NULL,'Nehemiah',16),
 (17,1,'Esther',NULL,'Mordecai',17),
 (18,1,'Job',NULL,'Unknown',18),
 (19,1,'Psalms',NULL,'David, Asaph, Solomon, Heman, Ethan, Moses, and the Sons of Korah',19),
 (20,1,'Proverbs',NULL,'Solomon, Agur, and Lemuel',20),
 (21,1,'Ecclesiastes',NULL,'Solomon',21),
 (22,1,'Song of Solomon',NULL,'Solomon',22),
 (23,1,'Isaiah',NULL,'Isaiah',23),
 (24,1,'Jeremiah',NULL,'Jerehmiah',24),
 (25,1,'Lamentations',NULL,'Jeremiah',25),
 (26,1,'Ezekiel',NULL,'Ezekiel',26),
 (27,1,'Daniel',NULL,'Daniel',27),
 (28,1,'Hosea',NULL,'Hosea',28),
 (29,1,'Joel',NULL,'Joel',29),
 (30,1,'Amos',NULL,'Amos',30),
 (31,1,'Obadiah',NULL,'Obadiah',31),
 (32,1,'Jonah',NULL,'Jonah',32),
 (33,1,'Micah',NULL,'Micah',33),
 (34,1,'Nahum',NULL,'Nahum',34),
 (35,1,'Habakkuk',NULL,'Habakkuk',35),
 (36,1,'Zephaniah',NULL,'Zephaniah',36),
 (37,1,'Haggai',NULL,'Haggai',37),
 (38,1,'Zechariah',NULL,'Zechariah',38),
 (39,1,'Malachi',NULL,'Malachi',39),
 (40,2,'Matthew',NULL,'Matthew',40),
 (41,2,'Mark',NULL,'(John) Mark',41),
 (42,2,'Luke',NULL,'Luke',42),
 (43,2,'John',NULL,'John',43),
 (44,2,'Acts',NULL,'Luke',44),
 (45,2,'Romans',NULL,'Paul',45),
 (46,2,'1 Corinthians',NULL,'Paul',46),
 (47,2,'2 Corinthians',NULL,'Paul',47),
 (48,2,'Galatians',NULL,'Paul',48),
 (49,2,'Ephesians',NULL,'Paul',49),
 (50,2,'Philippians',NULL,'Paul',50),
 (51,2,'Colossians',NULL,'Paul',51),
 (52,2,'1 Thessalonians',NULL,'Paul, Silvanus, and Timothy',52),
 (53,2,'2 Thessalonians',NULL,'Paul, Silvanus, and Timothy',53),
 (54,2,'1 Timothy',NULL,'Paul',54),
 (55,2,'2 Timothy',NULL,'Paul',55),
 (56,2,'Titus',NULL,'Paul',56),
 (57,2,'Philemon',NULL,'Paul',57),
 (58,2,'Hebrews',NULL,'Unknown',58),
 (59,2,'James',NULL,'James',59),
 (60,2,'1 Peter',NULL,'Peter',60),
 (61,2,'2 Peter',NULL,'Peter',61),
 (62,2,'1 John',NULL,'John',62),
 (63,2,'2 John',NULL,'John',63),
 (64,2,'3 John',NULL,'John',64),
 (65,2,'Jude',NULL,'Jude',65),
 (66,2,'Revelation',NULL,'John',66);
INSERT INTO "Testaments" ("Id","Name") VALUES (1,'Old Testament'),
 (2,'New Testament');
COMMIT;
