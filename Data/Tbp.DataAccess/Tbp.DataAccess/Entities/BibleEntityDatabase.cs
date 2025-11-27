using Adaptive.Intelligence.Shared;
using Adaptive.Intelligence.Shared.IO;
using Tbp.DataAccess.Entities.Tables;

namespace Tbp.DataAccess.Entities
{
    /// <summary>
    /// Provides a database context for containing Bible entities.
    /// </summary>
    /// <seealso cref="DisposableObjectBase" />
    public sealed class BibleEntityDatabase : DisposableObjectBase
    {
        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="BibleEntityDatabase"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public BibleEntityDatabase()
        {
            BibleSectionBooks = new BibleSectionBookTable();
            BibleSections = new BibleSectionTable();
            Books = new BookTable();
            Chapters = new ChapterTable();
            Commentaries = new CommentaryTable();
            CommentaryEntries = new CommentaryEntryTable();
            CommentaryEntryText = new CommentaryEntryTextTable();
            CommentaryEntryVerses = new CommentaryEntryVerseTable();
            Testaments = new TestamentTable();
            Translations = new TranslationTable();
            Verses = new VerseTable();
            VerseTexts = new VerseTextTable();

        }
        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><b>true</b> to release both managed and unmanaged resources;
        /// <b>false</b> to release only unmanaged resources.</param>
        protected override void Dispose(bool disposing)
        {
            if (!IsDisposed && disposing)
            {
                BibleSectionBooks?.Dispose();
                BibleSections?.Dispose();
                Books?.Dispose();
                Chapters?.Dispose();
                Commentaries?.Dispose();
                CommentaryEntries?.Dispose();
                CommentaryEntryText?.Dispose();
                CommentaryEntryVerses?.Dispose();
                Testaments?.Dispose();
                Translations?.Dispose();
                Verses?.Dispose();
                VerseTexts?.Dispose();
            }

            BibleSectionBooks = null;
            BibleSections = null;
            Books = null;
            Chapters = null;
            Commentaries = null;
            CommentaryEntries = null;
            CommentaryEntryText = null;
            CommentaryEntryVerses = null;
            Testaments = null;
            Translations = null;
            Verses = null;
            VerseTexts = null;
            base.Dispose(disposing);
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets the reference to the BibleSectionBooks table.
        /// </summary>
        /// <value>
        /// The <see cref="BibleSectionBookTable"/> instance.
        /// </value>
        public BibleSectionBookTable? BibleSectionBooks { get; private set; }

        /// <summary>
        /// Gets the reference to the BibleSections table.
        /// </summary>
        /// <value>
        /// The <see cref="BibleSectionTable"/> instance.
        /// </value>
        public BibleSectionTable? BibleSections { get; private set; }

        /// <summary>
        /// Gets the reference to the Books table.
        /// </summary>
        /// <value>
        /// The <see cref="BookTable"/> instance.
        /// </value>
        public BookTable? Books { get; private set; }

        /// <summary>
        /// Gets the reference to the Chapters table.
        /// </summary>
        /// <value>
        /// The <see cref="ChapterTable"/> instance.
        /// </value>
        public ChapterTable? Chapters { get; private set; }

        /// <summary>
        /// Gets the reference to the Commentaries table.
        /// </summary>
        /// <value>
        /// The <see cref="CommentaryTable"/> instance.
        /// </value>
        public CommentaryTable? Commentaries { get; private set; }

        /// <summary>
        /// Gets the reference to the CommentaryEntries table.
        /// </summary>
        /// <value>
        /// The <see cref="CommentaryEntryTable"/> instance.
        /// </value>
        public CommentaryEntryTable? CommentaryEntries { get; private set; }

        /// <summary>
        /// Gets the reference to the CommentaryEntryTexts table.
        /// </summary>
        /// <value>
        /// The <see cref="CommentaryEntryTextTable"/> instance.
        /// </value>
        public CommentaryEntryTextTable? CommentaryEntryText { get; private set; }

        /// <summary>
        /// Gets the reference to the CommentaryEntryVerses table.
        /// </summary>
        /// <value>
        /// The <see cref="CommentaryEntryVerseTable"/> instance.
        /// </value>
        public CommentaryEntryVerseTable? CommentaryEntryVerses { get; private set; }

        /// <summary>
        /// Gets the reference to the Testaments table.
        /// </summary>
        /// <value>
        /// The <see cref="TestamentTable"/> instance.
        /// </value>
        public TestamentTable? Testaments { get; private set; }

        /// <summary>
        /// Gets the reference to the Translations table.
        /// </summary>
        /// <value>
        /// The <see cref="TranslationTable"/> instance.
        /// </value>
        public TranslationTable? Translations { get; private set; }

        /// <summary>
        /// Gets the reference to the Verses table.
        /// </summary>
        /// <value>
        /// The <see cref="VerseTable"/> instance.
        /// </value>
        public VerseTable? Verses { get; private set; }

        /// <summary>
        /// Gets the reference to the VerseTexts table.
        /// </summary>
        /// <value>
        /// The <see cref="VerseTextTable"/> instance.
        /// </value>
        public VerseTextTable? VerseTexts { get; private set; }
        #endregion

        #region Public Methods / Functions
        /// <summary>
        /// Clears the memory content of the instance.
        /// </summary>
        public void Clear()
        {
            BibleSectionBooks?.Clear();
            BibleSections?.Clear();
            Books?.Clear();
            Chapters?.Clear();
            Commentaries?.Clear();
            CommentaryEntries?.Clear();
            CommentaryEntryText?.Clear();
            CommentaryEntryVerses?.Clear();
            Testaments?.Clear();
            Translations?.Clear();
            Verses?.Clear();
            VerseTexts?.Clear();
        }

        /// <summary>
        /// Loads the content using the specified reader.
        /// </summary>
        /// <param name="reader">
        /// The <see cref="ISafeBinaryReader"/> reader instance used to read the data from the data source.
        /// </param>
        public void Load(ISafeBinaryReader reader)
        {
            int lastId = reader.ReadInt32();
            IdGenerator.SetLastId(lastId);
            BibleSectionBooks?.Load(reader);
            BibleSections?.Load(reader);
            Books?.Load(reader);
            Chapters?.Load(reader);
            Commentaries?.Load(reader);
            CommentaryEntries?.Load(reader);
            CommentaryEntryText?.Load(reader);
            CommentaryEntryVerses?.Load(reader);
            Testaments?.Load(reader);
            Translations?.Load(reader);
            Verses?.Load(reader);
            VerseTexts?.Load(reader);
        }

        /// <summary>
        /// Saves the content using the specified writer.
        /// </summary>
        /// <param name="writer">
        /// The <see cref="ISafeBinaryWriter"/> writer instance used to write the data to the data source.
        /// </param>
        public void Save(ISafeBinaryWriter writer)
        {
            writer.Write(IdGenerator.GetLastId());

            BibleSectionBooks?.Save(writer);
            BibleSections?.Save(writer);
            Books?.Save(writer);
            Chapters?.Save(writer);
            Commentaries?.Save(writer);
            CommentaryEntries?.Save(writer);
            CommentaryEntryText?.Save(writer);
            CommentaryEntryVerses?.Save(writer);
            Testaments?.Save(writer);
            Translations?.Save(writer);
            Verses?.Save(writer);
            VerseTexts?.Save(writer);
            writer.Flush();
        }
        #endregion

    }
}
