using Adaptive.Intelligence.Shared;
using Tbp.DataAccess.Services;
using Tbp.IO;

namespace Tbp.Model
{
    /// <summary>
    /// Provides the central class for loading, managing, and saving Bible data.
    /// </summary>
    /// <seealso cref="DisposableObjectBase" />
    public sealed class BibleManager : DisposableObjectBase
    {
        #region Private Member Declarations
        /// <summary>
        /// The data access service reference.
        /// </summary>
        private DataAccessService? _service = TbpServices.DataAccessService;

        /// <summary>
        /// The last result of an operation.
        /// </summary>
        private OperationalResult? _lastResult;
        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="BibleManager"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public BibleManager()
        {
        }

        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing">
        /// <b>true</b> to release both managed and unmanaged resources;
        /// <b>false</b> to release only unmanaged resources.
        /// </param>
        protected override void Dispose(bool disposing)
        {
            if (!IsDisposed && disposing)
            {
            }

            _service = null;
            _lastResult = null;
            base.Dispose(disposing);
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets the reference to the list of Testaments.
        /// </summary>
        /// <value>
        /// A <see cref="TestamentCollection"/> containing the list of testaments.
        /// </value>
        public TestamentCollection Testaments
        {
            get
            {
                if (_service == null || _service.TestamentService == null)
                    return new TestamentCollection();
                else
                    return new TestamentCollection(_service.TestamentService.GetAll());
            }
        }

        /// <summary>
        /// Gets the reference to the list of translations.
        /// </summary>
        /// <value>
        /// A <see cref="TranslationCollection"/> containing the list of translations.
        /// </value>
        public TranslationCollection Translations
        {
            get
            {
                if (_service == null || _service.TranslationService == null)
                    return new TranslationCollection();
                else
                    return new TranslationCollection(_service.TranslationService.GetAll());
            }
        }
        #endregion

        #region Public Methods / Functions
        /// <summary>
        /// Adds the new translation record and empty placeholder records for the verses.
        /// </summary>
        /// <param name="newTranslation">
        /// The new <see cref="Translation"/> instance to be added.
        /// </param>
        public async Task AddNewTranslationAsync(Translation newTranslation)
        {
            if (_service != null && 
                _service.TranslationService != null && 
                _service.VerseService != null)
            {
                // Add the translation object.
                _service.TranslationService.AddTranslation(newTranslation.Entity);

                // Create the empty verse records.
                await _service.VerseService.CreateEmptyVersesForTranslationAsync(newTranslation.Id).ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Clears all in-memory content and creates a blank database from a template.
        /// </summary>
        public async Task CreateEmptyTemplateAsync()
        {
            await Task.Yield();

            if (_service != null)
                await _service.CreateEmptyTemplateAsync().ConfigureAwait(false);
        }

        /// <summary>
        /// Loads the data from the specified file.
        /// </summary>
        /// <param name="fileName">A string containing the fully-qualified path and name of the file to load.</param>
        /// <param name="mode">
        /// An <see cref="IoMode"/> enumerated value indicating the format of the file to load.
        /// </param>
        /// <returns>
        /// <b>true</b> if the data is loaded successfully; otherwise, returns <b>false</b>.
        /// </returns>
        public bool LoadData(string fileName, IoMode mode)
        {
            bool success = false;
            if (_service != null)
            {
                _lastResult = _service.LoadData(fileName, mode);
                success = _lastResult.Success;
            }
            return success;
        }

        /// <summary>
        /// Loads the data from the specified file.
        /// </summary>
        /// <param name="fileName">A string containing the fully-qualified path and name of the file to load.</param>
        /// <param name="mode">
        /// An <see cref="IoMode"/> enumerated value indicating the format of the file to load.
        /// </param>
        /// <returns>
        /// <b>true</b> if the data is loaded successfully; otherwise, returns <b>false</b>.
        /// </returns>
        public async Task<bool> LoadDataAsync(string fileName, IoMode mode)
        {
            bool success = false;
            if (_service != null)
            {
                _lastResult = await _service.LoadDataAsync(fileName, mode).ConfigureAwait(false);
                success = _lastResult.Success;
            }
            return success;
        }

        /// <summary>
        /// Saves the data to the specified file.
        /// </summary>
        /// <param name="fileName">
        /// A string containing the fully-qualified path and name of the file to write.
        /// </param>
        /// <param name="mode">
        /// An <see cref="IoMode"/> enumerated value indicating the format of the file to write.
        /// </param>
        /// <returns>
        /// <b>true</b> if the data is saved successfully; otherwise, returns <b>false</b>.
        /// </returns>
        public bool SaveData(string fileName, IoMode mode)
        {
            bool success = false;
            if (_service != null)
            {
                _lastResult = _service.Checkpoint(fileName, mode);
                success = _lastResult.Success;
            }
            return success;
        }

        /// <summary>
        /// Saves the data to the specified file.
        /// </summary>
        /// <param name="fileName">
        /// A string containing the fully-qualified path and name of the file to write.
        /// </param>
        /// <param name="mode">
        /// An <see cref="IoMode"/> enumerated value indicating the format of the file to write.
        /// </param>
        /// <returns>
        /// <b>true</b> if the data is saved successfully; otherwise, returns <b>false</b>.
        /// </returns>
        public async Task<bool> SaveDataAsync(string fileName, IoMode mode)
        {
            bool success = false;
            if (_service != null)
            {
                _lastResult = await _service.CheckpointAsync(fileName, mode).ConfigureAwait(false);
                success = _lastResult.Success;
            }
            return success;
        }
        #endregion
    }
}