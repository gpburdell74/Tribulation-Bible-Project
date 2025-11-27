using Adaptive.Intelligence.Shared;
using Adaptive.Intelligence.Shared.IO;
using Tbp.DataAccess.Bases;

namespace Tbp.DataAccess.IO
{
    /// <summary>
    /// Provides the basic implementation for a reader/writer handling entity records.
    /// </summary>
    /// <seealso cref="IDisposable" />
    public abstract class ReaderWriterBase<T> : DisposableObjectBase, IReaderWriter<T>
        where T : EntityBase<T>
    {
        #region Public Methods / Functions
        /// <summary>
        /// Reads the entity from the provided source.
        /// </summary>
        /// <param name="reader">
        /// The <see cref="ISafeBinaryReader" /> instance used to read the content.</param>
        /// <returns>
        /// The <typeparamref name="T" /> that was read from the source.
        /// </returns>
        public T Read(ISafeBinaryReader reader)
        {
            T newRecord = Activator.CreateInstance<T>();

            ReadFields(reader, newRecord);

            return newRecord;
        }

        /// <summary>
        /// Reads a list of <typeparamref name="T" /> values from the data source.
        /// </summary>
        /// <param name="reader">
        /// The <see cref="ISafeBinaryReader" /> instance used to read the content.
        /// </param>
        /// <returns>
        /// A <see cref="List{Task}" /> of <typeparamref name="T" /> instances.
        /// </returns>
        public List<T> ReadList(ISafeBinaryReader reader)
        {
            int length = reader.ReadInt32();
            List<T> recordList = new List<T>(length);

            for (int count = 0; count < length; count++)
            {
                recordList.Add(Read(reader));
            }
            return recordList;
        }
        /// <summary>
        /// Writes the entity to the data store.
        /// </summary>
        /// <param name="writer">The <see cref="ISafeBinaryWriter" /> instance used to write the content.</param>
        /// <param name="entity">The <typeparamref name="T" /> instance to be written.</param>
        public void Write(ISafeBinaryWriter writer, T entity)
        {
            WriteFields(writer, entity);
            writer.Flush();
        }

        /// <summary>
        /// Writes the list of entities to the data store.
        /// </summary>
        /// <param name="writer">The <see cref="ISafeBinaryWriter" /> instance used to write the content.</param>
        /// <param name="entities"></param>
        public void WriteList(ISafeBinaryWriter writer, List<T> entities)
        {
            int length = entities.Count;
            writer.Write(length);
            for(int count = 0; count < length; count++)
            {
                Write(writer, entities[count]);
            }
            writer.Flush();
        }
        #endregion

        #region Protected Abstract Methods / Functions
        /// <summary>
        /// Reads the fields from the data source into the specified object instance.
        /// </summary>
        /// <param name="reader">
        /// The <see cref="ISafeBinaryReader"/> instance used to read the data.
        /// </param>
        /// <param name="newRecord">
        /// The new entity/record instance of <typeparamref name="T"/> to be populated.
        /// </param>
        protected abstract void ReadFields(ISafeBinaryReader reader, T newRecord);

        /// <summary>
        /// Writes the fields to the data source from the specified object instance.
        /// </summary>
        /// <param name="writer">
        /// The <see cref="ISafeBinaryReader"/> instance used to write the data.
        /// </param>
        /// <param name="record">
        /// The new entity/record instance of <typeparamref name="T"/> to be written.
        /// </param>
        protected abstract void WriteFields(ISafeBinaryWriter writer, T record);
        #endregion
    }
}