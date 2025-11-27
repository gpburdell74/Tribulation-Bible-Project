using Adaptive.Intelligence.Shared;
using Tbp.DataAccess;
using Tbp.DataAccess.Bases;

namespace Tbp.Model;

/// <summary>
/// Provides the base implementation for collections that contain model objects.
/// </summary>
/// <typeparam name="T">
/// The data type of the entity being represented by the model class.
/// </typeparam>
/// <typeparam name="D">
/// The data type of the data access class used to perform data operations.
/// </typeparam>
/// <seealso cref="List{T}" />
/// <seealso cref="ModelBase{T, D}"/>
public abstract class ModelCollectionBase<ModelType, EntityType, DataAccessType> : 
    AdaptiveCollectionBase<ModelType>, IDisposable
    where ModelType : ModelBase<EntityType, DataAccessType>
    where EntityType : EntityBase<EntityType>
    where DataAccessType : IDataAccess<EntityType>
{
    #region Private Member Declarations
    /// <summary>
    /// The data access reference.
    /// </summary>
    private DataAccessType? _da;
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="TranslationCollection"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    protected ModelCollectionBase()
    {
        _da = CreateDataAccessReference();
    }
    /// <summary>
    /// Releases unmanaged and - optionally - managed resources.
    /// </summary>
    /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            Clear();
        }
        _da = default(DataAccessType);
        GC.SuppressFinalize(this);
    }
    /// <summary>
    /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
    }
    /// <summary>
    /// Finalizes an instance of the <see cref="AdaptiveCollectionBase{T}" /> class.
    /// </summary>
    ~ModelCollectionBase()
    {
        Dispose(false);
    }
    #endregion

    #region Protected Properties
    /// <summary>
    /// Gets the reference to the data access instance.
    /// </summary>
    /// <value>
    /// The <typeparamref name="DataAccessType"/> instance to use for data operations.
    /// </value>
    protected DataAccessType DataAccess
    {
        get
        {
            if (_da == null)
                _da = CreateDataAccessReference();
            return _da;
        }
    }
    #endregion


    #region Private Methosd / Functions
    /// <summary>
    /// Creates and returns the reference to the data access instance to use.
    /// </summary>
    /// <returns>
    /// An instance of <typeparamref name="DataAccessType"/> used for data access operations.
    /// </returns>
    protected abstract DataAccessType CreateDataAccessReference();

    /// <summary>
    /// Loads the list of the entities from the data source.
    /// </summary>
    protected virtual void LoadEntities()
    {
        if (_da != null)
        {
            List<EntityType> entityList = _da.GetAll();

            foreach (EntityType entity in entityList)
            {
                ModelType newInstance = (ModelType)Activator.CreateInstance(typeof(ModelType), entity)!;
                Add(newInstance);
            }
        }
    }
    #endregion
}
