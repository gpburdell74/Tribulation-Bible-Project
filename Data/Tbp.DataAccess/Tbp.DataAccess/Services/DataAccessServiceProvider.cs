using Adaptive.Intelligence.Shared;

namespace Tbp.DataAccess.Services;

/// <summary>
/// Provides the mechanism for creating and/or returning the reference to the data access service.
/// </summary>
/// <seealso cref="DisposableObjectBase" />
/// <seealso cref="IServiceProvider" />
public sealed class DataAccessServiceProvider : DisposableObjectBase, IServiceProvider
{
    #region Private Member Declarations
    /// <summary>
    /// The service instance.
    /// </summary>
    private DataAccessService? _service;
    /// <summary>
    /// The thread synchronization instance.
    /// </summary>
    private readonly object _syncRoot = new object();
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="DataAccessServiceProvider"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public DataAccessServiceProvider()
    {
        _service = new DataAccessService();
    }

    /// <summary>
    /// Releases unmanaged and - optionally - managed resources.
    /// </summary>
    /// <param name="disposing"><b>true</b> to release both managed and unmanaged resources;
    /// <b>false</b> to release only unmanaged resources.</param>
    protected override void Dispose(bool disposing)
    {
        _service = null;
        base.Dispose(disposing);
    }
    #endregion

    #region Public Methods / Functions
    /// <summary>
    /// Gets the reference to the <see cref="DataAccessService"/> service instance.
    /// </summary>
    /// <returns>
    /// The reference to the <see cref="DataAccessService"/> service instance., or <b>null</b>.
    /// </returns>
    public DataAccessService? GetService()
    {
        return (DataAccessService?)GetService(typeof(DataAccessService));
    }

    /// <summary>
    /// Gets the service object of the specified type.
    /// </summary>
    /// <param name="serviceType">An object that specifies the type of service object to get.</param>
    /// <returns>
    /// A service object of type <paramref name="serviceType" />.
    /// -or-
    /// <see langword="null" /> if there is no service object of type <paramref name="serviceType" />.
    /// </returns>
    public object? GetService(Type serviceType)
    {
        DataAccessService? serviceReference = null;

        lock (_syncRoot)
        {
            if (serviceType == typeof(DataAccessService))
            {
                serviceReference = _service;
            }
        }
        return serviceReference;
    }
    #endregion
}
