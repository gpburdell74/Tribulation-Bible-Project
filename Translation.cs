using Adaptive.Intelligence.Shared;
using Tbp.DataAccess;
using Tbp.DataAccess.Entities;

namespace Tbp.Model
{
    /// <summary>
    /// Represents and manages a translation of the Bible.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="TranslationEntity"/>
    public sealed class Translation : ModelBase<TranslationEntity, TranslationDataAccess>
    {
        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="Translation"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public Translation() : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Translation"/> class.
        /// </summary>
        /// <param name="dataAccess">
        /// The <see cref="TranslationDataAccess"/> instance to use for operations.
        /// </param>
        /// <param name="translationRecord">
        /// The entity ued to populate the model instance.
        /// </param>
        public Translation(TranslationEntity translationRecord) : base(translationRecord)
        {
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets or sets the abbreviation for the translation.
        /// </summary>
        /// <value>
        /// A string containing the abbreviation value.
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
        /// Gets or sets the description text.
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
        /// Gets or sets the name of the translation.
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
        /// Gets or sets the name of the primary author / translator.
        /// </summary>
        /// <value>
        /// A string containing the name value.
        /// </value>
        public string? PrimaryAuthor
        {
            get => Entity?.PrimaryAuthor;
            set
            {
                if (Entity != null && Entity.PrimaryAuthor != value)
                {
                    Entity.PrimaryAuthor = value;
                    OnPropertyChanged(nameof(PrimaryAuthor));
                }
            }
        }

        /// <summary>
        /// Gets or sets the name of the primary source, if provided.
        /// </summary>
        /// <value>
        /// A string containing the name value.
        /// </value>
        public string? Source
        {
            get => Entity?.Source;
            set
            {
                if (Entity != null && Entity.Source != value)
                {
                    Entity.Source = value;
                    OnPropertyChanged(nameof(Source));
                }
            }
        }
        #endregion

        #region Protected Method Overrides
        /// <summary>
        /// Creates and returns the reference to the data access instance to use.
        /// </summary>
        /// <returns>
        /// The <see cref="TranslationDataAccess"/> instance to be used.
        /// </returns>
        protected override TranslationDataAccess CreateDataAccessReference()
        {
            return Service.TranslationService;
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

            TranslationEntity? record = DataAccess.GetById(id);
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
        /// Returns a string representing the instance.
        /// </summary>
        /// <returns>
        /// A <see cref="string" /> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            return Name ?? string.Empty;
        }
        #endregion
    }
}