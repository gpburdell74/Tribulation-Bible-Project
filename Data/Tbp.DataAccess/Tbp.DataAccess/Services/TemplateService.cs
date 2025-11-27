using Adaptive.Intelligence.Csv;
using Adaptive.Intelligence.Shared.IO;
using Tbp.DataAccess.Entities;

namespace Tbp.DataAccess.Services
{
    /// <summary>
    /// Provides services for creating and using an empty template database.
    /// </summary>
    public static class TemplateService
    {
        #region Public Methods / Functions
        /// <summary>
        /// Creates the empty template objects from the application resources.
        /// </summary>
        /// <returns>
        /// The <see cref="BibleEntityDatabase"/> instance that was created.
        /// </returns>
        public static BibleEntityDatabase CreateEmptyTemplate()
        {
            BibleEntityDatabase newDb = new BibleEntityDatabase();

            // Read the local resources and expand the data.
            byte[] fileData = Resources.BibleTemplate;
            byte[]? expanded = AdaptiveCompression.Decompress(fileData);
            if (expanded != null)
            {
                MemoryStream ms = new MemoryStream(expanded);
                SafeBinaryReader reader = new SafeBinaryReader(ms);

                newDb.Load(reader);

                reader.Dispose();
                ms.Dispose();
            }
            return newDb;
        }

        /// <summary>
        /// Imports content from a specifically-formatted CSV file.
        /// </summary>
        /// <param name="sourceFile">
        /// A string containing the fully-qualified path and name of the source file.
        /// </param>
        /// <param name="db">
        /// The <see cref="BibleEntityDatabase"/> instance to be populated.
        /// </param>
        /// <param name="verseColumn">
        /// The index of the column tha specifies the book, chapter, and verse.
        /// </param>
        /// <param name="translationColumn">
        /// The index of the column that contains the content for a specific translation.
        /// </param>
        public static void ImportFromCsv(BibleEntityDatabase db, string sourceFile, int verseColumn, int translationColumn)
        {
            // Open the file for reading.
            FileStream? sourceStream = SafeIO.OpenFileForExclusiveRead(sourceFile);
            if (sourceStream != null)
            {
                // Load the CSV data.
                List<List<string>>? list = LoadCsvRowData(sourceStream);
                if (list != null)
                {
                    // Create the translation instance.
                    TranslationEntity translation = CreateTranslationRecord(db, list[0][translationColumn]);

                    // Import each row as a verse text.
                    int rowCount = list.Count;
                    for (int count = 1; count < rowCount; count++)
                    {
                        System.Diagnostics.Debug.WriteLine(count.ToString());
                        string address = list[count][verseColumn];
                        string text = list[count][translationColumn];
                        ImportRow(db, translation.Id, address, text);
                    }
                }

                sourceStream.Dispose();
            }
        }
        #endregion

        #region Private Methods / Functions
        /// <summary>
        /// Loads the data from a CSV file into multiple rows.
        /// </summary>
        /// <param name="sourceStream">
        /// The source <see cref="Stream"/> to read from.
        /// </param>
        /// <returns>
        /// A <see cref="List{T}"/> of <see cref="List{T}"/> of <see cref="string"/> values.
        /// The first list is the list of rows, the second / inner list is the list of column values.
        /// </returns>
        private static List<List<string>>? LoadCsvRowData(Stream sourceStream)
        {
            // Load the CSV data.
            CsvReader reader = new CsvReader(sourceStream, true);
            List<List<string>>? list = reader.ReadRawDataRows(false);
            reader.Dispose();

            return list;
        }

        /// <summary>
        /// Creates the translation entity record.
        /// </summary>
        /// <param name="db">
        /// The <see cref="BibleEntityDatabase"/> database instance.
        /// </param>
        /// <param name="translationName">
        /// A string containing the name of the translation.
        /// </param>
        /// <returns>
        /// The new <see cref="TranslationEntity"/> instance.
        /// </returns>
        private static TranslationEntity CreateTranslationRecord(BibleEntityDatabase db, string translationName)
        {
            // Create the translation instance.
            TranslationEntity translation = new TranslationEntity
            {
                Name = translationName,
                Source = "CSV Import"
            };
            if (db.Translations != null)
                db.Translations.Insert(translation);

            return translation;
        }

        /// <summary>
        /// Parses the string to extract the book name, and chapter and verse numbers.
        /// </summary>
        /// <param name="bookChapterVerse">
        /// A string containing the book, chapter, and verse in the format:
        /// [book name][space][chapter number]:[verse number]
        /// </param>
        /// <returns>
        /// An <see cref="ImportMappingData"/> instance containing the parsed values.
        /// </returns>
        private static ImportMappingData ParseBookChapterAndVerse(string bookChapterVerse)
        {
            // Expected Format:
            //
            // <book name><space><chapter number>:<verse number>
            //
            int lastSpaceIndex = bookChapterVerse.LastIndexOf(" ");
            string bookName = bookChapterVerse.Substring(0, lastSpaceIndex);
            string address = bookChapterVerse.Substring(lastSpaceIndex + 1);

            // Parse the chapter and verse.
            int separatorIndex = address.IndexOf(":");
            string chapterNumber = address.Substring(0, separatorIndex);
            string verseNumber = address.Substring(separatorIndex + 1);

            if (bookName == "Psalm")
                bookName = "Psalms";

            ImportMappingData data = new ImportMappingData
            {
                BookName = bookName,
                ChapterNumber = Convert.ToInt32(chapterNumber),
                VerseNumber = Convert.ToInt32(verseNumber)
            };
            return data;
        }

        /// <summary>
        /// Imports the CSV row data.
        /// </summary>
        /// <param name="db">
        /// The <see cref="BibleEntityDatabase"/> database instance to import data into.
        /// </param>
        /// <param name="translationId">
        /// An integer specifying the translation ID value.
        /// </param>
        /// <param name="bookChapterVerse">
        /// A string containing the book, chapter, and verse in the format:
        /// [book name][space][chapter number]:[verse number]
        /// </param>
        /// <param name="text">
        /// A string containing the text of the verse.
        /// </param>
        private static void ImportRow(BibleEntityDatabase db, int translationId, string bookChapterVerse, string text)
        {
            // Parse the "address" (aka Exodus 3:5).
            ImportMappingData data = ParseBookChapterAndVerse(bookChapterVerse);

            if (db.Books != null && db.Chapters != null && db.Verses != null && db.VerseTexts != null)
            {
                
                // Find the book...
                BookEntity? bookRecord = db.Books.GetByName(data.BookName);
                if (bookRecord != null)
                {
                    // Find the chapter...
                    ChapterEntity? chapterRecord = db.Chapters.GetByNumber(bookRecord.Id, data.ChapterNumber);
                    if (chapterRecord != null)
                    {
                        // Find the verse record...
                        VerseEntity? verse = db.Verses.GetByNumber(chapterRecord.Id, data.VerseNumber);
                        if (verse != null)
                        {
                            // Create a verse text record specific to this translation.
                            VerseTextEntity verseText = new VerseTextEntity
                            {
                                VerseId = verse.Id,
                                TranslationId = translationId,
                                Text = text
                            };
                            db.VerseTexts.Insert(verseText);
                        }
                    }
                }
            }
        }
        #endregion
    }
}
