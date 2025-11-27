using Tbp.DataAccess;
using Tbp.DataAccess.Entities;
using Tbp.DataAccess.Services;

namespace Tbp.Model
{
    /// <summary>
    /// Represents and manages a book of the Bible.
    /// </summary>
    /// <seealso cref="ModelBase" />
    /// <seealso cref="BookEntity"/>
    /// <seealso cref="BookDataAccess"/>
    public sealed class Book : ModelBase<BookEntity, BookDataAccess>
    {
        #region Private Member Declarations
        /// <summary>
        /// The list of chapters in the book.
        /// </summary>
        private ChapterCollection? _chapters;
        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="Book"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public Book()
        {
            _chapters = new ChapterCollection();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Translation"/> class.
        /// </summary>
        /// <param name="translationRecord">
        /// The entity ued to populate the model instance.
        /// </param>
        public Book(BookEntity translationRecord) : base(translationRecord)
        {
            _chapters = new ChapterCollection();
        }

        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><b>true</b> to release both managed and unmanaged resources;
        /// <b>false</b> to release only unmanaged resources.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _chapters?.Dispose();
            }

            _chapters = null;
            base.Dispose(disposing);
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets or sets the name or description of the author(s).
        /// </summary>
        /// <value>
        /// A string containing the author or author's names, if available.
        /// </value>
        public string? Author
        {
            get => Entity?.Author;
            set
            {
                if (Entity != null && Entity.Author != value)
                {
                    Entity.Author = value;
                    OnPropertyChanged(nameof(Author));
                }
            }
        }

        /// <summary>
        /// Gets or sets the abbreviation for the book.
        /// </summary>
        /// <value>
        /// A string containing the abbreviation.
        /// </value>
        public string? Abbreviation
        {
            get => Entity?.Abbreviation;
            set
            {
                if (Entity != null && Entity.Abbreviation != value)
                {
                    Entity.Abbreviation = value;
                    OnPropertyChanged(nameof(Abbreviation));
                }
            }
        }

        /// <summary>
        /// Gets the reference to the list of chapters in the book.
        /// </summary>
        /// <value>
        /// The <see cref="ChapterCollection"/> instance containing the list of chapters.
        /// </value>
        public ChapterCollection? Chapters => _chapters;

        /// <summary>
        /// Gets the number of chapters in the book.
        /// </summary>
        /// <value>
        /// An integer specifying the chapter count.
        /// </value>
        public int ChapterCount
        {
            get
            {
                if (_chapters == null)
                    return 0;
                else
                    return _chapters.Count;
            }
        }

        /// <summary>
        /// Gets or sets the description of the book.
        /// </summary>
        /// <value>
        /// A string containing the description.
        /// </value>
        public string? Description
        {
            get => Entity?.Description;
            set
            {
                if (Entity != null && Entity.Description != value)
                {
                    Entity.Description = value;
                    OnPropertyChanged(nameof(Description));
                }
            }
        }

        /// <summary>
        /// Gets or sets the name of the book (commonly used in English).
        /// </summary>
        /// <value>
        /// A string containing the name value.
        /// </value>
        public string? Name
        {
            get => Entity?.Name;
            set
            {
                if (Entity != null && Entity.Name != value)
                {
                    Entity.Name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        /// <summary>
        /// Gets or sets the ordinal index of the book in the Bible.
        /// </summary>
        /// <value>
        /// An integer indicating the absolute ordinal index (1  - 66).
        /// </value>
        public int OrdinalIndex
        {
            get
            {
                if (Entity == null)
                    return -1;
                else
                    return Entity.OrdinalIndex;
            }
            set
            {
                if (Entity != null && Entity.OrdinalIndex != value)
                {
                    Entity.OrdinalIndex = value;
                    OnPropertyChanged(nameof(OrdinalIndex));
                }
            }
        }

        /// <summary>
        /// Gets or sets the text specifying the original language name of the book, if available.
        /// </summary>
        /// <value>
        /// A string containing the original name.
        /// </value>
        public string? OriginalName
        {
            get => Entity?.OriginalName;
            set
            {
                if (Entity != null && Entity.OriginalName != value)
                {
                    Entity.OriginalName = value;
                    OnPropertyChanged(nameof(OriginalName));
                }
            }
        }

        /// <summary>
        /// Gets or sets the ID of the testament to which the book belongs.
        /// </summary>
        /// <value>
        /// An integer containing the ID value.
        /// </value>
        public int TestamentId
        {
            get
            {
                if (Entity == null)
                {
                    return -1;
                }
                else
                {
                    return Entity.TestamentId;
                }
            }
            set
            {
                if (Entity != null && Entity.TestamentId != value)
                {
                    Entity.TestamentId = value;
                    OnPropertyChanged(nameof(TestamentId));
                }
            }
        }

        /// <summary>
        /// Gets or sets the ordinal index of the book within its Testament section.
        /// </summary>
        /// <value>
        /// An integer indicating the index value.
        /// </value>
        public int TestamentOrdinalIndex
        {
            get
            {
                if (Entity == null)
                {
                    return -1;
                }
                else
                {
                    return Entity.TestamentOrdinalIndex;
                }
            }
            set
            {
                if (Entity != null && Entity.TestamentOrdinalIndex != value)
                {
                    Entity.TestamentOrdinalIndex = value;
                    OnPropertyChanged(nameof(TestamentOrdinalIndex));
                }
            }
        }
        #endregion

        #region Protected Method Overrides
        /// <summary>
        /// Creates and returns the reference to the data access instance to use.
        /// </summary>
        /// <returns>
        /// An instance of <see cref="BookDataAccess"/> to use for data operations.
        /// </returns>
        protected override BookDataAccess CreateDataAccessReference()
        {
            return Service.BookService!;
        }

        /// <summary>
        /// Gets the reference to the specified chapter.
        /// </summary>
        /// <param name="chapterNumber">
        /// An integer specifying the chapter number.
        /// </param>
        /// <returns>
        /// The <see cref="Chapter"/> instance for the specified number, or <b>null</b> if not present.
        /// </returns>
        public Chapter? GetChapter(int chapterNumber)
        {
            Chapter? chapterReference = null;

            if (_chapters != null)
            {
                chapterReference = _chapters.GetByNumber(chapterNumber);
            }
            return chapterReference;
        }

        /// <summary>
        /// Performs the operation to delete the current instance.
        /// </summary>
        /// <returns>
        ///   <b>true</b> if the operation is successful; otherwise, returns <b>false</b> .
        /// </returns>
        protected override bool PerformDelete()
        {
            bool success = false;

            if (Entity == null)
            {
                success = true;
            }
            else 
            {
                success = DataAccess.Delete(Entity.Id);
            }

            return success;
        }

        /// <summary>
        /// When overridden in a derived class, perform the process of loading the content of the instance.
        /// </summary>
        /// <param name="id">An integer containing the ID of the record to be loaded.</param>
        /// <returns></returns>
        protected override bool PerformLoad(int id)
        {
            bool success = false;

            BookEntity? record = DataAccess.GetById(id);
            if (record != null)
            {
                success = true;
                LoadEntity(record);
            }
            return success;
        }

        /// <summary>
        /// Performs the operation to save / store the current instance.
        /// </summary>
        /// <returns>
        ///   <b>true</b> if the operation is successful; otherwise, returns <b>false</b>.
        /// </returns>
        protected override bool PerformSave()
        {
            bool success = false;

            if (Entity != null)
            {
                success = DataAccess.Save(Entity);
            }

            return success;
        }
        #endregion

        #region Public Methods / Functions
        /// <summary>
        /// Loads the chapters for the book, as per the specified translation.
        /// </summary>
        public void LoadChapters(int translationId)
        {
            _chapters?.Clear();
            if (Entity != null)
            {
                List<ChapterEntity>? chapterList = Service.ChapterService.LoadChaptersForBook(Entity.Id);
                if (chapterList != null)
                {
                    foreach (ChapterEntity chapterRecord in chapterList)
                    {
                        Chapter chapter = new Chapter(chapterRecord);
                        if (_chapters != null)
                            _chapters.Add(chapter);
                    }
                }
            }
        }

        /// <summary>
        /// Returns a string representing the instance.
        /// </summary>
        /// <returns>
        /// A <see cref="System.String" /> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            return Name ?? string.Empty;
        }
        #endregion
    }
}