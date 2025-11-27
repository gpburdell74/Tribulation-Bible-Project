using Tbp.DataAccess;
using Tbp.DataAccess.Bases;
using Tbp.DataAccess.Services;

namespace Tbp.Model
{
    /// <summary>
    /// Provides the base implementation for the model classes.
    /// </summary>
    /// <typeparam name="T">
    /// The data type of the entity being represented by the model class.
    /// </typeparam>
    /// <typeparam name="D">
    /// The data type of the data access class used to perform data operations.
    /// </typeparam>
    public abstract class ModelBase<T, D> : ModelBase
        where T : EntityBase<T>
        where D : IDataAccess<T>
    {

        #region Private Member Declarations
        /// <summary>
        /// The validation messages list.
        /// </summary>
        private T? _entity;

        /// <summary>
        /// The data access reference.
        /// </summary>
        private D? _da;

        /// <summary>
        /// The reference to the data access service.
        /// </summary>
        private DataAccessService? _service;

        #endregion

        #region Constructor / Dispose Methods

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelBase"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        protected ModelBase() : base()
        {
            _service = TbpServices.DataAccessService;
            _entity = Activator.CreateInstance<T>();
            _da = CreateDataAccessReference();
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="ModelBase"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        protected ModelBase(T entity) : base()
        {
            _entity = entity;
            _service = TbpServices.DataAccessService;
            _da = CreateDataAccessReference();
        }

        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><b>true</b> to release both managed and unmanaged resources;
        /// <b>false</b> to release only unmanaged resources.</param>
        protected override void Dispose(bool disposing)
        {
            _da = default(D);
            _entity = null;
            _service = null;
            base.Dispose(disposing);
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets or sets the ID of the data record.
        /// </summary>
        /// <value>
        /// An integer containing the ID value.
        /// </value>
        public int Id
        {
            get
            {
                if (_entity != null)
                    return _entity.Id;
                else
                    return -1;
            }
            set
            {
                if (_entity != null)
                {
                    _entity.Id = value;
                    OnPropertyChanged(nameof(Id));
                }
            }
        }
        #endregion

        #region Protected Properties
        /// <summary>
        /// Gets the reference to the data access instance.
        /// </summary>
        /// <value>
        /// The <typeparamref name="D"/> data access instance.
        /// </value>
        protected D DataAccess => _da!;

        /// <summary>
        /// Gets the reference to the underlying entity.
        /// </summary>
        /// <value>
        /// The <typeparamref name="T"/> instance containing the data record.
        /// </value>
        internal T? Entity => _entity;

        /// <summary>
        /// Gets the reference to the data access service.
        /// </summary>
        /// <value>
        /// The <see cref="DataAccessService"/> instance for the application.
        /// </value>
        protected DataAccessService Service
        {
            get
            {
                if (_service == null)
                    _service = TbpServices.DataAccessService;

                return _service!;
            }
        }
        #endregion

        #region Protected Methods / Functions
        /// <summary>
        /// Creates and returns the reference to the data access instance to use.
        /// </summary>
        /// <returns>
        /// An instance of <typeparamref name="D"/>.
        /// </returns>
        protected abstract D CreateDataAccessReference();

        /// <summary>
        /// Sets the internal entity reference to the specified instance.
        /// </summary>
        /// <param name="entity">
        /// The new <typeparamref name="T"/> entity instance to use.
        /// </param>
        protected internal void LoadEntity(T entity)
        {
            _entity?.Dispose();
            _entity = entity;
        }
        #endregion

        #region Public Methods / Functions
        /// <summary>
        /// Performs the operation to delete the current instance.
        /// </summary>
        /// <returns>
        ///   <b>true</b> if the operation is successful; otherwise, returns <b>false</b> .
        /// </returns>
        public override bool Delete()
        {
            bool success = base.Delete();
            if (success)
            {
                _entity?.Dispose();
                _entity = null;
            }
            return success;
        }
        #endregion
    }
}
