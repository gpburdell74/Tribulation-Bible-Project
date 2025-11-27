using System.Text;
using Tbp.DataAccess;
using Tbp.DataAccess.Entities;
using Tbp.Model;

/// <summary>
/// Represents and manages a chapter of a book of the Bible.
/// </summary>
/// <seealso cref="ModelBase" />
/// <seealso cref="ChapterEntity"/>
/// <seealso cref="ChapterDataAccess"/>
public sealed class Chapter : ModelBase<ChapterEntity, ChapterDataAccess>
{
    #region Private Member Declarations
    /// <summary>
    /// The list of verses in the chapter.
    /// </summary>
    private VerseCollection? _verses;

    /// <summary>
    /// The cached text content for the chapter.
    /// </summary>
    private string? _cachedText;

    private int _lastTranslationId;
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="Chapter"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public Chapter()
    {
        _verses = new VerseCollection();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Translation"/> class.
    /// </summary>
    /// <param name="translationRecord">
    /// The entity ued to populate the model instance.
    /// </param>
    public Chapter(ChapterEntity translationRecord) : base(translationRecord)
    {
        _verses = new VerseCollection();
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
            _verses?.Dispose();
        }

        _verses = null;
        base.Dispose(disposing);
    }
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets or sets the ID of the book to which this chapter belongs.
    /// </summary>
    /// <value>
    /// An integer containing the ID value.
    /// </value>
    public int BookId
    {
        get
        {
            if (Entity == null)
                return -1;
            else
                return Entity.BookId;
        }
        set
        {
            if (Entity != null && Entity.BookId != value)
            {
                Entity.BookId = value;
                OnPropertyChanged(nameof(BookId));
            }
        }
    }

    /// <summary>
    /// Gets the text that was cached from the last verses rendering.
    /// </summary>
    /// <value>
    /// A string containing the cached text, or <b>null</b>.
    /// </value>
    public string? CachedText => _cachedText;

    /// <summary>
    /// Gets or sets the description.
    /// </summary>
    /// <value>
    /// A string containing The description.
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
    /// Gets or sets the chapter number.
    /// </summary>
    /// <value>
    /// An integer containing the chapter number.
    /// </value>
    public int Number
    {
        get
        {
            if (Entity == null)
                return -1;
            else
                return Entity.Number;
        }
        set
        {
            if (Entity != null && Entity.Number != value)
            {
                Entity.Number = value;
                OnPropertyChanged(nameof(Number));
            }
        }
    }

    /// <summary>
    /// Gets the reference to the list of verses in the chapter.
    /// </summary>
    /// <value>
    /// The <see cref="VerseCollection"/> instance containing the list of verses.
    /// </value>
    public VerseCollection? Verses => _verses;
    #endregion

    #region Protected Method Overrides
    /// <summary>
    /// Creates and returns the reference to the data access instance to use.
    /// </summary>
    /// <returns>
    /// An instance of <see cref="ChapterDataAccess"/> to use for data operations.
    /// </returns>
    protected override ChapterDataAccess CreateDataAccessReference()
    {
        return Service.ChapterService;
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

        ChapterEntity? record = DataAccess.GetById(id);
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
    /// Loads the verses for the chapter, as per the specified trnaslation.
    /// </summary>
    public void LoadVerses(int translationId)
    {
        _verses?.Clear();
        _verses = new VerseCollection();

        if (Entity != null)
        {
            List<VerseEntity>? verseList = Service.VerseService.LoadVersesForChapter(Entity.Id);
            if (verseList != null)
            {
                foreach (VerseEntity verseRecord in verseList)
                {
                    Verse verse = new Verse(verseRecord);
                    verse.TranslationId = translationId;
                    _verses.Add(verse);
                }
            }
        }
    }

    /// <summary>
    /// Concatenates the text of the verses in the chapter for display.
    /// </summary>
    /// <returns>
    /// A string containing the text content.
    /// </returns>
    public string ConcatenateVersesForDisplay()
    {
        StringBuilder builder = new StringBuilder();

        if (_verses == null || _verses.Count == 0)
        {
            _verses = new VerseCollection();
            _verses.Load(Id);
        }

        if (_verses != null)
        {
            for (int index = 0; index < _verses.Count; index++)
            {
                builder.AppendLine(_verses[index].ToString());
            }
            _cachedText = builder.ToString();
        }
        return _cachedText ?? string.Empty;
    }

    /// <summary>
    /// Returns a string representing the chapter.
    /// </summary>
    /// <returns>
    /// A <see cref="string" /> that represents this instance.
    /// </returns>
    public override string ToString()
    {
        return "Chapter " + Number;
    }
    #endregion
}