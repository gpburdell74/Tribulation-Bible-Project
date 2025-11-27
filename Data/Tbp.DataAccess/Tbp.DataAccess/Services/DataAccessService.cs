using Adaptive.Intelligence.Shared;
using Adaptive.Intelligence.Shared.IO;
using Tbp.DataAccess.Entities;
using Tbp.IO;

namespace Tbp.DataAccess.Services;

/// <summary>
/// Provides access to the data source / storage mechanism.
/// </summary>
/// <seealso cref="IServiceProvider" />
public sealed class DataAccessService : DisposableObjectBase
{
    #region Private Methods / Functions
    /// <summary>
    /// The synchronization root instance.
    /// </summary>
    private readonly object _syncRoot = new object();
    /// <summary>
    /// The database instance.
    /// </summary>
    private BibleEntityDatabase? _db;

    private BookDataAccess? _bookDa;
    private ChapterDataAccess? _chapterDa;
    private TestamentDataAccess? _testamentDa;
    private TranslationDataAccess? _translationDa;
    private VerseDataAccess? _verseDa;
    private VerseTextDataAccess? _verseTextDa;

    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="DataAccessService"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public DataAccessService()
    {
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
            ClearData();
            _bookDa?.Dispose();
            _chapterDa?.Dispose();
            _testamentDa?.Dispose();
            _translationDa?.Dispose();
            _verseDa?.Dispose();
            _verseTextDa?.Dispose();
        }

        _db = null;
        _bookDa = null;
        _chapterDa = null;
        _testamentDa = null;
        _translationDa = null;
        _verseDa = null;
        _verseTextDa = null;

        base.Dispose(disposing);
    }
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets the reference to the database instance to work with.
    /// </summary>
    /// <value>
    /// The <see cref="BibleEntityDatabase"/> instance, or <b>null</b>.
    /// </value>
    public BibleEntityDatabase? DataStore => _db;

    /// <summary>
    /// Gets the reference to the data access instance for <see cref="BookEntity"/> objects.
    /// </summary>
    /// <value>
    /// A <see cref="BookDataAccess"/> instance.
    /// </value>
    public BookDataAccess? BookService => _bookDa;

    /// <summary>
    /// Gets the reference to the data access instance for <see cref="ChapterEntity"> objects.
    /// </summary>
    /// <value>
    /// A <see cref="ChapterDataAccess"/> instance.
    /// </value>
    public ChapterDataAccess? ChapterService => _chapterDa;

    /// <summary>
    /// Gets the reference to the data access instance for <see cref="TestamentEntity"> objects.
    /// </summary>
    /// <value>
    /// A <see cref="TestamentDataAccess"/> instance.
    /// </value>
    public TestamentDataAccess? TestamentService => _testamentDa;

    /// <summary>
    /// Gets the reference to the data access instance for <see cref="Translation"> objects.
    /// </summary>
    /// <value>
    /// A <see cref="TranslationDataAccess"/> instance.
    /// </value>
    public TranslationDataAccess? TranslationService => _translationDa;

    /// <summary>
    /// Gets the reference to the data access instance for <see cref="VerseEntity"> objects.
    /// </summary>
    /// <value>
    /// A <see cref="VerseDataAccess"/> instance.
    /// </value>
    public VerseDataAccess? VerseService => _verseDa;

    /// <summary>
    /// Gets the reference to the data access instance for <see cref="VerseTextEntity"> objects.
    /// </summary>
    /// <value>
    /// A <see cref="VerseTextDataAccess"/> instance.
    /// </value>
    public VerseTextDataAccess? VerseTextService => _verseTextDa;

    #endregion

    #region Public Methods / Functions

    #region Load / Clear / Save
    /// <summary>
    /// Removes the data content from memory.
    /// </summary>
    public void ClearData()
    {
        lock (_syncRoot)
        {

            _db?.Dispose();
            _db = null;

            _bookDa?.Dispose();
            _chapterDa?.Dispose();
            _testamentDa?.Dispose();
            _translationDa?.Dispose();
            _verseDa?.Dispose();
            _verseTextDa?.Dispose();

            _bookDa = null;
            _chapterDa = null;
            _testamentDa = null;
            _translationDa = null;
            _verseDa = null;
            _verseTextDa = null;

            GC.Collect();
        }
    }

    /// <summary>
    /// Clears all in-memory content and creates a blank database from a template.
    /// </summary>
    public async Task CreateEmptyTemplateAsync()
    {
        await Task.Yield();

        ClearData();
        IdGenerator.SetLastId(0);

        _db = TemplateService.CreateEmptyTemplate();
        CreateDataServices();
    }

    /// <summary>
    /// Loads the data content from the specified file, using the specified format.
    /// </summary>
    /// <param name="fileName">
    /// A string containing the fully-qualified path and name of the file.
    /// </param>
    /// <param name="mode">
    /// An <see cref="IoMode"/> enumerated value indicating the expected data format.
    /// </param>
    /// <returns>
    /// An <see cref="OperationalResult"/> instance describing the result of the operation.
    /// </returns>
    public OperationalResult LoadData(string fileName, IoMode mode)
    {
        OperationalResult result = new OperationalResult();

        // Clear memory.
        ClearData();

        // Attempt to open the file for reading.
        MemoryStream? sourceStream = ReadFile(fileName, result);
        if (result.Success && sourceStream != null)
        {
            // Create the reader based on the I/O mode.
            using ISafeBinaryReader? reader = IoFactory.CreateReader(sourceStream, mode);
            if (reader == null)
            {
                result.SetFailureMessage("Failed to read data from the loaded file.");
            }
            else
            {
                LoadDatabase(reader, result);
            }
            sourceStream.Dispose();

            CreateDataServices();
        }
        return result;
    }

    /// <summary>
    /// Loads the data content from the specified file, using the specified format.
    /// </summary>
    /// <param name="fileName">
    /// A string containing the fully-qualified path and name of the file.
    /// </param>
    /// <param name="mode">
    /// An <see cref="IoMode"/> enumerated value indicating the expected data format.
    /// </param>
    /// <returns>
    /// An <see cref="OperationalResult"/> instance describing the result of the operation.
    /// </returns>
    public async Task<OperationalResult> LoadDataAsync(string fileName, IoMode mode)
    {
        OperationalResult result = new OperationalResult();

        // Clear memory.
        ClearData();

        // Attempt to open the file for reading.
        MemoryStream? sourceStream = await ReadFileAsync(fileName, result).ConfigureAwait(false);
        if (result.Success && sourceStream != null)
        {
            // Create the reader based on the I/O mode.
            using ISafeBinaryReader? reader = IoFactory.CreateReader(sourceStream, mode);
            if (reader == null)
            {
                result.SetFailureMessage("Failed to read data from the loaded file.");
            }
            else
            {
                await LoadDatabaseAsync(reader, result).ConfigureAwait(false);
            }
            sourceStream.Dispose();
            CreateDataServices();
        }
        return result;
    }

    /// <summary>
    /// Saves the data content to the specified file, using the specified format.
    /// </summary>
    /// <param name="fileName">
    /// A string containing the fully-qualified path and name of the file.
    /// </param>
    /// <param name="mode">
    /// An <see cref="IoMode"/> enumerated value indicating the expected data format.
    /// </param>
    /// <returns>
    /// An <see cref="OperationalResult"/> instance describing the result of the operation.
    /// </returns>
    public OperationalResult Checkpoint(string fileName, IoMode mode)
    {
        OperationalResult result = new OperationalResult();

        if (_db != null)
        {
            if (SafeIO.FileExists(fileName))
            {
                SafeIO.DeleteFile(fileName);
            }
            FileStream? destinationStream = SafeIO.OpenFileForExclusiveWrite(fileName);
            if (destinationStream == null)
            {
                result.SetFailureMessage("Could not create destination file for writing.");
            }
            else
            {
                using ISafeBinaryWriter? writer = IoFactory.CreateWriter(destinationStream, mode);
                if (writer == null)
                {
                    result.SetFailureMessage("Could not write to the output file.");
                }
                else
                {
                    lock (_syncRoot)
                    {
                        try
                        {
                            _db.Save(writer);
                            writer.Flush();
                            result.Success = true;
                        }
                        catch (Exception ex)
                        {
                            result.SetFailureMessage("Error during checkpoint operation.");
                            result.AddException(ex);
                        }
                    }
                }
                destinationStream.Flush();
                destinationStream.Close();
                destinationStream.Dispose();
            }
        }
        else
        {
            result.SetFailureMessage("No file open to be saved.");
        }

        return result;
    }

    /// <summary>
    /// Saves the data content to the specified file, using the specified format.
    /// </summary>
    /// <param name="fileName">
    /// A string containing the fully-qualified path and name of the file.
    /// </param>
    /// <param name="mode">
    /// An <see cref="IoMode"/> enumerated value indicating the expected data format.
    /// </param>
    /// <returns>
    /// An <see cref="OperationalResult"/> instance describing the result of the operation.
    /// </returns>
    public async Task<OperationalResult> CheckpointAsync(string fileName, IoMode mode)
    {
        OperationalResult result = new OperationalResult();

        if (_db != null)
        {
            if (SafeIO.FileExists(fileName))
            {
                SafeIO.DeleteFile(fileName);
            }
            FileStream? destinationStream = SafeIO.OpenFileForExclusiveWrite(fileName);
            if (destinationStream == null)
            {
                result.SetFailureMessage("Could not create destination file for writing.");
            }
            else
            {
                using ISafeBinaryWriter? writer = IoFactory.CreateWriter(destinationStream, mode);
                if (writer == null)
                {
                    result.SetFailureMessage("Could not write to the output file.");
                }
                else
                {
                    await Task.Yield();
                    lock (_syncRoot)
                    {
                        try
                        {
                            _db.Save(writer);
                            writer.Flush();
                            result.Success = true;
                        }
                        catch (Exception ex)
                        {
                            result.SetFailureMessage("Error during checkpoint operation.");
                            result.AddException(ex);
                        }
                    }
                }
                await destinationStream.FlushAsync().ConfigureAwait(false);
                destinationStream.Close();
                await destinationStream.DisposeAsync().ConfigureAwait(false);
            }
        }
        else
        {
            result.SetFailureMessage("No file open to be saved.");
        }

        return result;
    }
    #endregion

    #endregion

    #region Private Methods / Functions

    /// <summary>
    /// Creates the data access service instances.
    /// </summary>
    private void CreateDataServices()
    {
        if (_db != null)
        {
            _bookDa = new BookDataAccess(_db);
            _chapterDa = new ChapterDataAccess(_db);
            _testamentDa = new TestamentDataAccess(_db);
            _translationDa = new TranslationDataAccess(_db);
            _verseDa = new VerseDataAccess(_db);
            _verseTextDa = new VerseTextDataAccess(_db);
        }
    }

    /// <summary>
    /// Attempts to read the source file into memory.
    /// </summary>
    /// <param name="fileName">
    /// A string containing the fully-qualified path and name of the file.
    /// </param>
    /// <param name="result">
    /// An <see cref="OperationalResult"/> from the caller containing the result of the operation.
    /// </param>
    /// <returns>
    /// A <see cref="MemoryStream"/> containing the data, if successful; otherwise, returns <b>null</b>.
    /// </returns>
    private MemoryStream? ReadFile(string fileName, OperationalResult result)
    {
        MemoryStream? data = null;

        if (!SafeIO.FileExists(fileName))
        {
            result.SetFailureMessage("The specified data file does not exist.");
        }
        else
        {
            FileStream? sourceStream = SafeIO.OpenFileForExclusiveRead(fileName);
            if (sourceStream == null)
            {
                result.SetFailureMessage($"Could not open the specified file:{fileName}");
            }
            else
            {
                byte[]? content = SafeIO.ReadBytesFromStream(sourceStream);
                if (content == null)
                {
                    result.SetFailureMessage($"Could not read from the specified file:{fileName}");
                    ByteArrayUtil.Clear(content);
                }
                else
                {
                    data = new MemoryStream(content);
                    result.Success = true;
                }
            }
        }
        return data;
    }

    /// <summary>
    /// Attempts to read the source file into memory.
    /// </summary>
    /// <param name="fileName">
    /// A string containing the fully-qualified path and name of the file.
    /// </param>
    /// <param name="result">
    /// An <see cref="OperationalResult"/> from the caller containing the result of the operation.
    /// </param>
    /// <returns>
    /// A <see cref="MemoryStream"/> containing the data, if successful; otherwise, returns <b>null</b>.
    /// </returns>
    private async Task<MemoryStream?> ReadFileAsync(string fileName, OperationalResult result)
    {
        MemoryStream? data = null;

        if (!SafeIO.FileExists(fileName))
        {
            result.SetFailureMessage("The specified data file does not exist.");
        }
        else
        {
            FileStream? sourceStream = SafeIO.OpenFileForExclusiveRead(fileName);
            if (sourceStream == null)
            {
                result.SetFailureMessage($"Could not open the specified file:{fileName}");
            }
            else
            {
                byte[]? content = await SafeIO.ReadBytesFromStreamAsync(sourceStream).ConfigureAwait(false);
                if (content == null)
                {
                    result.SetFailureMessage($"Could not read from the specified file:{fileName}");
                    ByteArrayUtil.Clear(content);
                }
                else
                {
                    data = new MemoryStream(content);
                    result.Success = true;
                }
            }
        }
        return data;
    }

    /// <summary>
    /// Attempts to load the database content into memory.
    /// </summary>
    /// <param name="reader">
    /// The <see cref="ISafeBinaryReader"/> instance used to read the data.
    /// </param>
    /// <param name="result">
    /// An <see cref="OperationalResult"/> from the caller containing the result of the operation.
    /// </param>
    private void LoadDatabase(ISafeBinaryReader reader, OperationalResult result)
    {
        lock (_syncRoot)
        {
            _db = new BibleEntityDatabase();
            try
            {
                _db.Load(reader);
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.SetFailureMessage("Could not read the database content.");
                result.AddException(ex);
            }
        }
    }

    /// <summary>
    /// Attempts to load the database content into memory.
    /// </summary>
    /// <param name="reader">
    /// The <see cref="ISafeBinaryReader"/> instance used to read the data.
    /// </param>
    /// <param name="result">
    /// An <see cref="OperationalResult"/> from the caller containing the result of the operation.
    /// </param>
    private async Task LoadDatabaseAsync(ISafeBinaryReader reader, OperationalResult result)
    {
        await Task.Yield();

        lock (_syncRoot)
        {
            _db = new BibleEntityDatabase();
            try
            {
                _db.Load(reader);
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.SetFailureMessage("Could not read the database content.");
                result.AddException(ex);
            }
        }
    }
}
#endregion
