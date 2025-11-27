using Adaptive.Intelligence.Shared;
using Tbp.DataAccess.Bases;
using Tbp.DataAccess.Entities;
using Tbp.DataAccess.Entities.Tables;
using Tbp.DataAccess.IO;

namespace Tbp.DataAccess
{
    /// <summary>
    /// Provides the base functionality and signature definition for classes that create and manipulate data records.
    /// </summary>
    /// <typeparam name="T">
    /// The data type of the data access table object the records are stored in.
    /// </typeparam>
    /// <typeparam name="E">
    /// The data type of the entity.
    /// </typeparam>
    /// <typeparam name="RW">
    /// The type of the reader/writer object used to load or save the content.
    /// </typeparam>
    /// <seealso cref="DisposableObjectBase" />
    /// <seealso cref="TableBase{T}"/>
    /// <seealso cref="EntityBase{T}"/>
    /// <seealso cref="ReaderWriterBase{T}"/>
    public abstract class DataAccessBase<T, E, RW> : DisposableObjectBase, IDataAccess<E>
        where T : TableBase<E, RW>
        where E : EntityBase<E>
        where RW : ReaderWriterBase<E>
    {
        #region Private Member Declarations
        /// <summary>
        /// The synchronization instance for thread sync.
        /// </summary>
        private readonly static object _syncRoot = new object();

        /// <summary>
        /// The reference to the in-memory database object.
        /// </summary>
        private BibleEntityDatabase? _db;

        /// <summary>
        /// The reference to the in-memory table reference.
        /// </summary>
        private T? _tableReference;
        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="DataAccessBase{T, E, RW}"/> class.
        /// </summary>
        /// <param name="db">
        /// A reference to the <see cref="BibleEntityDatabase"/> in-memory database.
        /// </param>
        /// <param name="tableReference">
        /// A reference to the entity table instance.
        /// </param>
        protected DataAccessBase(BibleEntityDatabase db, T? tableReference)
        {
            _db = db;
            _tableReference = tableReference;
        }
        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><b>true</b> to release both managed and unmanaged resources;
        /// <b>false</b> to release only unmanaged resources.</param>
        protected override void Dispose(bool disposing)
        {
            _db = null;
            _tableReference = null;
            base.Dispose(disposing);
        }
        #endregion

        #region Protected Methods
        /// <summary>
        /// Gets the reference to the data table.
        /// </summary>
        /// <value>
        /// The <typeparamref name="T"/> instance containing a list of records.
        /// </value>
        protected T? DataTable => _tableReference;
        #endregion

        #region Public Methods / Functions
        /// <summary>
        /// Gets a list of all the entities.
        /// </summary>
        /// <returns>
        /// A <see cref="List{T}"/> of <typeparamref name="E"/> instances.
        /// </returns>
        public virtual List<E> GetAll()
        {
            if (_tableReference == null)
                return new List<E>();
            else
                return _tableReference.GetAll();
        }

        /// <summary>
        /// Gets the reference to the entity instance with the specified ID value.
        /// </summary>
        /// <param name="id">
        /// An integer containing the ID value of the record to query for.
        /// </param>
        /// <returns>
        /// The instance of <typeparamref name="E"/>, or <b>null</b> if not found.
        /// </returns>
        public virtual E? GetById(int id)
        {
            E? record = null;

            if (_db != null && _tableReference != null)
            {
                lock (_syncRoot)
                {
                    record = _tableReference?.GetById(id);
                }
            }
            return record;
        }

        /// <summary>
        /// Deletes the entity record with the specified ID value.
        /// </summary>
        /// <param name="id">
        /// An integer specifying the ID value to query for.
        /// </param>
        /// <returns>
        /// <b>true</b> if the operation is successful; otherwise, returns <b>false</b>.
        /// </returns>
        public virtual bool Delete(int id)
        {
            bool success = false;
            if (_db != null && _tableReference != null)
            {
                lock (_syncRoot)
                {
                    success = _tableReference.Delete(id);
                }
            }
            return success;
        }

        /// <summary>
        /// Inserts or updates the entity record.
        /// </summary>
        /// <param name="record">
        /// The <typeparamref name="E"> entity to be saved.
        /// </param>
        /// <returns>
        /// <b>true</b> if the operation is successful; otherwise, returns <b>false</b>.
        /// </returns>
        public virtual bool Save(E record)
        {
            bool success = false;
            if (_db != null && _tableReference != null)
            {
                lock (_syncRoot)
                {
                    if (_tableReference.Exists(record.Id))
                    {
                        success = _tableReference.Update(record);
                    }
                    else
                    {
                        success = _tableReference.Insert(record);
                    }
                }
            }
            return success;
        }
        #endregion
    }
}