using Adaptive.Intelligence.Shared;
using System.Reflection;
using Tbp.DataAccess;
using Tbp.DataAccess.Entities;
using Tbp.DataAccess.Services;

namespace Tbp.Model
{
    /// <summary>
    /// Represents and manages a verse in the Bible.
    /// </summary>
    /// <seealso cref="BusinessBase{T}" />
    public sealed class Verse : ModelBase<VerseEntity, VerseDataAccess>
    {
        #region Private Member Declarations
        /// <summary>
        /// The entity containing the text.
        /// </summary>
        private VerseTextEntity? _text;
        
        /// <summary>
        /// The translation ID.
        /// </summary>
        private int _translationId;
        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="Verse"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public Verse()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Translation"/> class.
        /// </summary>
        /// <param name="translationRecord">
        /// The entity ued to populate the model instance.
        /// </param>
        public Verse(VerseEntity verseRecord) : base(verseRecord)
        {
            LoadText();
        }

        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><b>true</b> to release both managed and unmanaged resources;
        /// <b>false</b> to release only unmanaged resources.</param>
        protected override void Dispose(bool disposing)
        {
            _translationId = 0;
            _text = null;
            base.Dispose(disposing);
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets or sets the ID of the containing chapter record.
        /// </summary>
        /// <value>
        /// An integer representing the chapter ID.
        /// </value>
        public int ChapterId
        {
            get
            {
                if (Entity == null)
                    return -1;
                else
                    return Entity.ChapterId;
            }
            set
            {
                if (Entity != null && Entity.ChapterId != value)
                {
                    Entity.ChapterId = value;
                    OnPropertyChanged(nameof(ChapterId));
                }
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the verse is a "red letter" verse.
        /// </summary>
        /// <value>
        ///   <c>true</c> if the verse is printed in red letters; otherwise, <c>false</c>.
        /// </value>
        public bool RedLetter
        {
            get
            {
                if (Entity == null)
                    return false;
                else
                    return Entity.RedLetter;
            }
            set
            {
                if (Entity != null && Entity.RedLetter != value)
                {
                    Entity.RedLetter = value;
                    OnPropertyChanged(nameof(RedLetter));
                }
            }
        }

        /// <summary>
        /// Gets or sets the number of the verse.
        /// </summary>
        /// <value>
        /// An integer containing the verse number.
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
        /// Gets or sets the text of the verse.
        /// </summary>
        /// <value>
        /// A string containing the text of the verse in the currently specified translation.
        /// </value>
        public string? Text
        {
            get
            {
                return _text?.Text;
            }
            set
            {
                if (_text == null && value != null)
                {
                    _text = new VerseTextEntity
                    {
                        VerseId = Entity!.Id,
                        TranslationId = _translationId,
                        Text = value
                    };
                    TbpServices.DataAccessService.VerseTextService!.Save(_text);
                }
                else
                {
                    if (_text != null)
                    {
                        _text.Text = value;
                        TbpServices.DataAccessService.VerseTextService!.Save(_text);
                        OnPropertyChanged(nameof(Text));
                    }
                }
            }
        }

        /// <summary>
        /// Gets or sets the ID of the translation the text is from.
        /// </summary>
        /// <value>
        /// An integer indicating the ID of the translation to pull the text from.
        /// </value>
        public int TranslationId
        {
            get => _translationId;
            set
            {
                if (_translationId != value)
                {
                    _translationId = value;
                    _text = null;
                    LoadText();
                    OnPropertyChanged(nameof(TranslationId));
                }
            }
        }
        #endregion

        #region Protected Method Overrides
        /// <summary>
        /// Creates and returns the reference to the data access instance to use.
        /// </summary>
        /// <returns>
        /// An instance of <see cref="VerseDataAccess"/> to use for data operations.
        /// </returns>
        protected override VerseDataAccess CreateDataAccessReference()
        {
            if (Service == null || Service.VerseService == null)
                throw new InvalidOperationException("The data access service has not been initialized.");

            return Service.VerseService;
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

            VerseEntity? record = DataAccess.GetById(id);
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
        /// Returns a string representing the verse.
        /// </summary>
        /// <returns>
        /// A <see cref="System.String" /> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            return $"{Number} {Text}";
        }
        #endregion

        #region Private Methods / Functions
        /// <summary>
        /// Loads the verses for the chapter.
        /// </summary>
        private void LoadText()
        {
            if (Service != null && Service.VerseTextService != null)
            {
                _text = Service.VerseTextService.GetEntityForTranslationAndVerse(_translationId, Entity!.Id);
            }
            else
            {
                _text = null;
            }
        }
        #endregion
    }
}

