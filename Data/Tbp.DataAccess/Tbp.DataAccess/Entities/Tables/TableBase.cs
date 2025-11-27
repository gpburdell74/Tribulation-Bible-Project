using Adaptive.Intelligence.Shared;
using Adaptive.Intelligence.Shared.IO;
using System.Collections.Concurrent;
using Tbp.DataAccess.Bases;
using Tbp.DataAccess.IO;

namespace Tbp.DataAccess.Entities.Tables
{
    /// <summary>
    /// Provides the base implementation for table classes managing collections of entities.
    /// </summary>
    /// <typeparam name="T">
    /// The data type of the entity being stored in the table.
    /// </typeparam>
    /// <typeparam name="RW">
    /// The data type of the reader-writer class to use for I/O operations.
    /// </typeparam>
    /// <seealso cref="DisposableObjectBase" />
    public abstract class TableBase<T, RW> : DisposableObjectBase 
        where T : EntityBase<T>
        where RW : IReaderWriter<T>
    {
        #region Private Member Declarations
        /// <summary>
        /// The list of records by ID.
        /// </summary>
        private ConcurrentDictionary<int, T>? _idIndex;

        /// <summary>
        /// The reader/writer instance to use.
        /// </summary>
        private IReaderWriter<T>? _readerWriter;
        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="TableBase{T, RW}"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        protected TableBase()
        {
            _idIndex = new ConcurrentDictionary<int, T>();
            _readerWriter = CreateReaderWriter();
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
                Clear();
            }

            _idIndex = null;
            _readerWriter = null;
            base.Dispose(disposing);
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets the number of items in the data table.
        /// </summary>
        /// <value>
        /// An integer specifying the number of records.
        /// </value>
        public int Count
        {
            get
            {
                if (_idIndex == null)
                    return 0;
                else
                    return _idIndex.Count;
            }
        }

        /// <summary>
        /// Gets the record at the specified index.
        /// </summary>
        /// <param name="index">
        /// An integer specifying the ordinal index of the record to find.
        /// </param>
        /// <returns>
        /// The reference to the <typeparamref name="T"/> record, if found; otherwise,
        /// returns <b>null</b>.
        /// </returns>
        public T? Record(int index)
        {
            T? record = null;
            if (_idIndex != null && _idIndex.Values.Count > index)
            {
                record = (T?)_idIndex.Values.ToList()[index];
            }
            return record;
        }

        /// <summary>
        /// Gets the reference to the table data.
        /// </summary>
        /// <value>
        /// An <see cref="IQueryable{T}"/> instance containing the table data.
        /// </value>
        protected IQueryable<T>? TableData
        {
            get
            {
                IQueryable<T>? list = null;
                if (_idIndex != null)
                {
                    list = _idIndex.Values.AsQueryable<T>();
                }
                return list;
            }
        }
        #endregion

        #region Public Methods / Functions
            /// <summary>
            /// Clears the memory content of the table.
            /// </summary>
        public void Clear()
        {
            _idIndex?.Clear();
            _idIndex = null;
            _readerWriter?.Dispose();
            _readerWriter = null;
        }
        /// <summary>
        /// Deletes the specified record.
        /// </summary>
        /// <param name="recordId">
        /// An integer specifying the record ID.
        /// </param>
        public virtual bool Delete(int recordId)
        {
            bool success = false;

            T? record = GetById(recordId);
            if (record != null && _idIndex != null)
            {
                _idIndex.Remove(recordId, out _);
                success = true;
            }
            return success;
        }

        /// <summary>
        /// Determines whether a record with the specified ID value already exists.
        /// </summary>
        /// <param name="id">
        /// An integer specifying the record ID to query for.
        /// </param>
        /// <returns>
        /// <b>true</b> if the record exists; otherwise, <b>false</b>.
        /// </returns>
        public bool Exists(int id)
        {
            return (_idIndex != null && _idIndex.ContainsKey(id));
        }

        /// <summary>
        /// Gets all the records in the list.
        /// </summary>
        /// <returns>
        /// A <see cref="List{T}"/> containing the records.
        /// </returns>
        public virtual List<T> GetAll()
        {
            if (_idIndex != null)
                return _idIndex.Values.ToList();
            else
                return new List<T>();
        }

        /// <summary>
        /// Gets the record that has the specified ID value.
        /// </summary>
        /// <param name="recordId">
        /// An integer specifying the record ID.
        /// </param>
        /// <returns>
        /// The entity of <typeparamref name="T"/> if found; otherwise, returns <b>null</b>.
        /// </returns>
        public virtual T? GetById(int recordId)
        {
            T? record = null;

            if (_idIndex != null)
            {
                if (_idIndex.ContainsKey(recordId))
                    record = _idIndex[recordId];
            }
            return record;
        }

        /// <summary>
        /// Adds / inserts a new record into the table.
        /// </summary>
        /// <param name="newRecord">
        /// The new record of <typeparamref name="T"/> to be added.
        /// </param>
        /// <returns>
        /// An integer containing the ID value of the new instance.
        /// </returns>
        public bool Insert(T newRecord)
        {
            bool success = false;

            if (_idIndex != null)
            {
                success = _idIndex.TryAdd(newRecord.Id, newRecord);
                if (success == false)
                    System.Diagnostics.Debug.WriteLine("X");
            }
            return success;
        }

        /// <summary>
        /// Loads the content of the table from the specified source stream.
        /// </summary>
        /// <param name="reader">
        /// The <see cref="ISafeBinaryReader"/> instance used to read the data content.
        /// </param>
        public void Load(ISafeBinaryReader reader)
        {
            if (_readerWriter != null && _idIndex != null)
            {
                _idIndex.Clear();
                List<T> records = _readerWriter.ReadList(reader);
                foreach(T record in records)
                {
                    _idIndex.TryAdd(record.Id, record);
                }
            }
        }

        /// <summary>
        /// Saves the content of the table to the specified destination stream.
        /// </summary>
        /// <param name="destinationStream">
        /// The source <see cref="Stream"/> instance to write to.
        /// </param>
        public void Save(ISafeBinaryWriter writer)
        {
            if (_idIndex != null && _readerWriter != null)
            {
                _readerWriter.WriteList(writer, _idIndex.Values.ToList());
            }
        }

        /// <summary>
        /// Updates an existing record in the table.
        /// </summary>
        /// <param name="newRecord">
        /// An instance of <typeparamref name="T"/> containing the data used to update the current entity
        /// with the same ID value.
        /// </param>
        public bool Update(T updatedRecord)
        {
            bool success = false;

            if (_idIndex != null)
            {
                T? record = GetById(updatedRecord.Id);
                if (record != null)
                {
                    record.CopyFrom(updatedRecord);
                    success = true;
                }
            }
            return success;
        }
        #endregion

        #region Protected Abstract Methods / Functions
        /// <summary>
        /// Creates the reader/writer instance used to read data or write data.
        /// </summary>
        /// <returns>
        /// An instance of <typeparamref name="RW"/>.
        /// </returns>
        protected abstract RW CreateReaderWriter();
        #endregion
    }
}
