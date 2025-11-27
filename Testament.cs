using System.Text;
using Tbp.DataAccess;
using Tbp.DataAccess.Entities;
using Tbp.Model;

/// <summary>
/// Represents and manages a record for the Old or New Testament(s).
/// </summary>
/// <seealso cref="ModelBase" />
/// <seealso cref="TestamentEntity"/>
/// <seealso cref="TestamentDataAccess"/>
public sealed class Testament : ModelBase<TestamentEntity, TestamentDataAccess>
{
    #region Private Member Declarations
    /// <summary>
    /// The list of books in the Testament.
    /// </summary>
    private BookCollection? _books;
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="Testament"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public Testament()
    {
        _books = new BookCollection();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Testament"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public Testament(TestamentEntity entity) : base(entity)
    {
        _books = new BookCollection();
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
            _books?.Dispose();
        }

        _books = null;
        base.Dispose(disposing);
    }
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets the reference to the list of books in the Testament.
    /// </summary>
    /// <value>
    /// The <see cref="BookCollection"/> instance containing the list of books.
    /// </value>
    public BookCollection? Books => _books;

    /// <summary>
    /// Gets or sets the name of the testament.
    /// </summary>
    /// <value>
    /// A string containing the testament name.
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
    #endregion

    #region Protected Method Overrides
    /// <summary>
    /// Creates and returns the reference to the data access instance to use.
    /// </summary>
    /// <returns>
    /// An instance of <see cref="TestamentDataAccess"/> to use for data operations.
    /// </returns>
    protected override TestamentDataAccess CreateDataAccessReference()
    {
        return Service.TestamentService!;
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

        TestamentEntity? record = DataAccess.GetById(id);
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
    /// Loads the list of books for the current testament.
    /// </summary>
    public void LoadBooks()
    {
        _books?.LoadForTestament(Id);
    }
    #endregion

    #region Private Methods / Functions
    #endregion
}