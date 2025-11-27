using Tbp.DataAccess.Entities;
using Tbp.DataAccess.Entities.Tables;
using static System.Collections.Specialized.BitVector32;
using static System.Reflection.Metadata.BlobBuilder;

namespace Tbp.DataAccess.Providers
{
    /// <summary>
    /// Provides static methods and functions for creating an "empty" Bible database.
    /// </summary>
    public static class BibleDataProvider
    {
        private static string[] Testaments = new string[]
        {
            "Old Testament",
            "New Testament"
        };

        private static string[] OldTestamentBooks = new string[]
        {
            "Genesis", "Exodus", "Leviticus", "Numbers", "Deuteronomy",
            "Joshua", "Judges", "Ruth", "1 Samuel", "2 Samuel",
            "1 Kings", "2 Kings", "1 Chronicles", "2 Chronicles", "Ezra",
            "Nehemiah", "Esther", "Job", "Psalms", "Proverbs",
            "Ecclesiastes", "Song of Solomon", "Isaiah", "Jeremiah", "Lamentations",
            "Ezekiel", "Daniel", "Hosea", "Joel", "Amos",
            "Obadiah", "Jonah", "Micah", "Nahum", "Habakkuk",
            "Zephaniah", "Haggai", "Zechariah", "Malachi"
        };

        private static string[] OldTestamentAbbrev = new string[]
{
            "Gen", "Exd", "Lev", "Num", "Deut",
            "Josh", "Judg", "Ruth", "1 Sam", "2 Sam",
            "1 Kgs", "2 Kgs", "1 Chron", "2 Chron", "Ezra",
            "Neh", "Est", "Job", "Ps", "Prov",
            "Eccles", "Song", "Isa", "Jer", "Lam",
            "Ezek", "Dan", "Hos", "Joel", "Amos",
            "Obad", "Jonah", "Mic", "Nah", "Hab",
            "Zeph", "Hag", "Zec", "Mal"
};

        private static string[] OldTestamentAuthors = new string[]
{
            "Moses", "Moses", "Moses", "Moses", "Moses",
            "Joshua", "Samuel", "Samuel", "Samuel, Nathan & Gad", "Samuel, Nathan & Gad",
            "Jeremiah", "Jeremiah", "Ezra", "Ezra", "Ezra",
            "Nehemiah", "Mordecai", "Job", "David and Others", "Solomon",
            "Solomon", "Solomon", "Isaiah", "Jeremiah", "Jeremiah",
            "Ezekiel", "Daniel", "Hosea", "Joel", "Amos",
            "Obadiah", "Jonah", "Micah", "Nahum", "Habakkuk",
            "Zephaniah", "Haggai", "Zechariah", "Malachi"
};


        private static string[] NewTestamentBooks = new string[]
        {
            "Matthew", "Mark", "Luke", "John", "Acts",
            "Romans", "1 Corinthians", "2 Corinthians", "Galatians", "Ephesians",
            "Philippians", "Colossians", "1 Thessalonians", "2 Thessalonians", "1 Timothy",
            "2 Timothy", "Titus", "Philemon", "Hebrews", "James",
            "1 Peter", "2 Peter", "1 John", "2 John", "3 John",
            "Jude", "Revelation"
        };

        private static string[] NewTestamentAbbrev = new string[]
{
            "Matt", "Mark", "Luke", "John", "Acts",
            "Rom", "1 Cor", "2 Cor", "Gal", "Eph",
            "Phil", "Col", "1 Thess", "2 Thess", "1 Tim",
            "2 Tim", "Titus", "Philem", "Heb", "James",
            "1 Pet", "2 Pet", "1 John", "2 John", "3 John",
            "Jude", "Rev"
};

        private static string[] NewTestamentAuthors = new string[]
        {
            "Matthew", "Mark", "Luke", "John", "Luke",
            "Paul", "Paul", "Paul", "Paul", "Paul",
            "Paul", "Paul", "Paul", "Paul", "Paul",
            "Paul", "Paul", "Paul", "Unknown", "James",
            "Peter", "Peter", "John", "John", "John",
            "Jude", "John"
        };
   

        public static List<TestamentEntity> CreateTestamentRecords()
        {
            List<TestamentEntity> list = new List<TestamentEntity>();
            list.Add(
                 new TestamentEntity
                 {
                     Name = Testaments[0]
                 });
            list.Add(
                 new TestamentEntity
                 {
                     Name = Testaments[1]
                 });
            return list;
        }
        
        public static List<BookEntity> CreateOldTestamentBooks(int testamentId)
        {
            List<BookEntity> books = new List<BookEntity>();

            int len = OldTestamentBooks.Length;
            for(int count = 0; count < len; count++)
            {
                BookEntity entity = new BookEntity
                { 
                    Name = OldTestamentBooks[count],
                    Abbreviation = OldTestamentAbbrev[count],
                    Author = OldTestamentAuthors[count],
                    Description = OldTestamentBooks[count],
                    OrdinalIndex = count,
                    TestamentId = testamentId,
                    TestamentOrdinalIndex = count
                };
                books.Add(entity);
            }
            return books;
        }
        public static List<BookEntity> CreateNewTestamentBooks(int testamentId)
        {
            List<BookEntity> books = new List<BookEntity>();
            int startOrdinal = 39;

            int len = NewTestamentBooks.Length;
            for (int count = 0; count < len; count++)
            {
                BookEntity entity = new BookEntity
                {
                    Name = NewTestamentBooks[count],
                    Abbreviation = NewTestamentAbbrev[count],
                    Author = NewTestamentAuthors[count],
                    Description = NewTestamentBooks[count],
                    OrdinalIndex = startOrdinal + count,
                    TestamentId = testamentId,
                    TestamentOrdinalIndex = count
                };
                books.Add(entity);
            }
            return books;
        }
        public static List<BibleSectionEntity> CreateBookSections()
        {
            List<BibleSectionEntity> sections = new List<BibleSectionEntity>();

            sections.Add(new BibleSectionEntity
            {
                SectionName = "Pentateuch"
            });

            sections.Add(new BibleSectionEntity
            {
                SectionName = "Historical Books"
            });

            sections.Add(new BibleSectionEntity
            {
                SectionName = "Wisdom Literature"
            });

            sections.Add(new BibleSectionEntity
            {
                SectionName = "Major Prophets"
            });

            sections.Add(new BibleSectionEntity
            {
                SectionName = "Minor Prophets"
            });

            sections.Add(new BibleSectionEntity
            {
                SectionName = "Gospels"
            });

            sections.Add(new BibleSectionEntity
            {
                SectionName = "Acts of the Apostles"
            });
            sections.Add(new BibleSectionEntity
            {
                SectionName = "Eschatology"
            });
            sections.Add(new BibleSectionEntity
            {
                SectionName = "Epistles"
            });

            return sections;
        }

        public static List<BibleSectionBookEntity> SetBibleSectionReferences(List<BibleSectionEntity> sections, BookTable books)
        {
            List<BibleSectionBookEntity> bookEntries = new List<BibleSectionBookEntity>();

            // Pentateuch.
            var pentateuch = sections[0];
            AddSectionBook(books, "Genesis", pentateuch.Id, 0, bookEntries);
            AddSectionBook(books, "Exodus", pentateuch.Id, 1, bookEntries);
            AddSectionBook(books, "Leviticus", pentateuch.Id, 2, bookEntries);
            AddSectionBook(books, "Numbers", pentateuch.Id, 3, bookEntries);
            AddSectionBook(books, "Deuteronomy", pentateuch.Id, 4, bookEntries);

            // Historical Books
            var historical = sections[1];
            AddSectionBook(books, "Joshua", historical.Id, 0, bookEntries);
            AddSectionBook(books, "Judges", historical.Id, 1, bookEntries);
            AddSectionBook(books, "Ruth", historical.Id, 2, bookEntries);
            AddSectionBook(books, "1 Samuel", historical.Id, 3, bookEntries);
            AddSectionBook(books, "2 Samuel", historical.Id, 4, bookEntries);
            AddSectionBook(books, "1 Kings", historical.Id, 5, bookEntries);
            AddSectionBook(books, "2 Kings", historical.Id, 6, bookEntries);
            AddSectionBook(books, "1 Chronicles", historical.Id, 7, bookEntries);
            AddSectionBook(books, "2 Chronicles", historical.Id, 8, bookEntries);
            AddSectionBook(books, "Ezra", historical.Id, 9, bookEntries);
            AddSectionBook(books, "Nehemiah", historical.Id, 10, bookEntries);
            AddSectionBook(books, "Esther", historical.Id, 11, bookEntries);
            AddSectionBook(books, "Job", historical.Id, 12, bookEntries);

            // Wisdom Literature
            var wisdom = sections[2];
            AddSectionBook(books, "Psalms", wisdom.Id, 0, bookEntries);
            AddSectionBook(books, "Proverbs", wisdom.Id, 1, bookEntries);
            AddSectionBook(books, "Ecclesiastes", wisdom.Id, 2, bookEntries);
            AddSectionBook(books, "Song of Solomon", wisdom.Id, 3, bookEntries);

            // Major Prophets
            var major = sections[3];
            AddSectionBook(books, "Isaiah", major.Id, 0, bookEntries);
            AddSectionBook(books, "Jeremiah", major.Id, 1, bookEntries);
            AddSectionBook(books, "Lamentations", major.Id, 2, bookEntries);
            AddSectionBook(books, "Ezekiel", major.Id, 3, bookEntries);
            AddSectionBook(books, "Daniel", major.Id, 4, bookEntries);

            // Minor prophets
            var minor = sections[4];
            AddSectionBook(books, "Hosea", minor.Id, 0, bookEntries);
            AddSectionBook(books, "Joel", minor.Id, 1, bookEntries);
            AddSectionBook(books, "Amos", minor.Id, 2, bookEntries);
            AddSectionBook(books, "Obadiah", minor.Id, 3, bookEntries);
            AddSectionBook(books, "Jonah", minor.Id, 4, bookEntries);
            AddSectionBook(books, "Micah", minor.Id, 5, bookEntries);
            AddSectionBook(books, "Nahum", minor.Id, 6, bookEntries);
            AddSectionBook(books, "Habakkuk", minor.Id, 7, bookEntries);
            AddSectionBook(books, "Zephaniah", minor.Id, 8, bookEntries);
            AddSectionBook(books, "Haggai", minor.Id, 9, bookEntries);
            AddSectionBook(books, "Zechariah", minor.Id, 10, bookEntries);
            AddSectionBook(books, "Malachi", minor.Id, 11, bookEntries);

            // Gospels
            var gospels = sections[5];
            AddSectionBook(books, "Matthew", gospels.Id, 0, bookEntries);
            AddSectionBook(books, "Mark", gospels.Id, 1, bookEntries);
            AddSectionBook(books, "Luke", gospels.Id, 2, bookEntries);
            AddSectionBook(books, "John", gospels.Id, 3, bookEntries);

            // Acts
            var acts = sections[6];
            AddSectionBook(books, "Acts", gospels.Id, 0, bookEntries);

            // Epistles
            var epistles = sections[7];
            AddSectionBook(books, "Romans", epistles.Id, 0, bookEntries);
            AddSectionBook(books, "1 Corinthians", epistles.Id, 1, bookEntries);
            AddSectionBook(books, "2 Corinthians", epistles.Id, 2, bookEntries);
            AddSectionBook(books, "Galatians", epistles.Id, 3, bookEntries);
            AddSectionBook(books, "Ephesians", epistles.Id, 4, bookEntries);
            AddSectionBook(books, "Philippians", epistles.Id, 5, bookEntries);
            AddSectionBook(books, "Colossians", epistles.Id, 6, bookEntries);
            AddSectionBook(books, "1 Thessalonians", epistles.Id, 7, bookEntries);
            AddSectionBook(books, "2 Thessalonians", epistles.Id, 8, bookEntries);
            AddSectionBook(books, "1 Timothy", epistles.Id, 9, bookEntries);
            AddSectionBook(books, "2 Timothy", epistles.Id, 10, bookEntries);
            AddSectionBook(books, "Titus", epistles.Id, 11, bookEntries);
            AddSectionBook(books, "Philemon", epistles.Id, 12, bookEntries);
            AddSectionBook(books, "Hebrews", epistles.Id, 13, bookEntries);
            AddSectionBook(books, "James", epistles.Id, 14, bookEntries);
            AddSectionBook(books, "1 Peter", epistles.Id, 15, bookEntries);
            AddSectionBook(books, "2 Peter", epistles.Id, 16, bookEntries);
            AddSectionBook(books, "1 John", epistles.Id, 17, bookEntries);
            AddSectionBook(books, "2 John", epistles.Id, 18, bookEntries);
            AddSectionBook(books, "3 John", epistles.Id, 19, bookEntries);
            AddSectionBook(books, "Jude", epistles.Id, 20, bookEntries);

            // Eschatology
            var revelation = sections[8];
            AddSectionBook(books, "Revelation", revelation.Id, 0, bookEntries);

            return bookEntries;
        }
        private static void AddSectionBook(BookTable books, string bookName, int sectionId, int index, List<BibleSectionBookEntity> bookEntries)
        {
            BookEntity book = books.GetByName(bookName);
            bookEntries.Add(new BibleSectionBookEntity { BookId = book.Id, BibleSectionId = sectionId, OrdinalIndex = index });

        }
    }
}
