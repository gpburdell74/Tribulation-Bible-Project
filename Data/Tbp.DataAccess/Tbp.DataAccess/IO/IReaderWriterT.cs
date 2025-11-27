using Adaptive.Intelligence.Shared.IO;

namespace Tbp.DataAccess.IO
{
    /// <summary>
    /// Provides the signature definition for all reader/writer implementations handling entity records.
    /// </summary>
    /// <seealso cref="IDisposable" />
    public interface IReaderWriter<T> : IReaderWriter
    {
        /// <summary>
        /// Reads the entity from the provided source.
        /// </summary>
        /// <param name="reader">
        /// The <see cref="ISafeBinaryReader"/> instance used to read the content.
        /// </param>
        /// <returns>
        /// The <typeparamref name="T"/> that was read from the source.
        /// </returns>
        T Read(ISafeBinaryReader reader);

        /// <summary>
        /// Reads a list of <typeparamref name="T"/> values from the data source.
        /// </summary>
        /// <param name="reader">
        /// The <see cref="ISafeBinaryReader"/> instance used to read the content.
        /// </param>
        /// <returns>
        /// A <see cref="List{T}"/> of <typeparamref name="T"/> instances.
        /// </returns>
        List<T> ReadList(ISafeBinaryReader reader);

        /// <summary>
        /// Writes the entity to the data store.
        /// </summary>
        /// <param name="writer">
        /// The <see cref="ISafeBinaryWriter"/> instance used to write the content.
        /// </param>
        /// <param name="entity">
        /// The <typeparamref name="T"/> instance to be written.
        /// </param>
        void Write(ISafeBinaryWriter writer, T entity);

        /// <summary>
        /// Writes the list of entities to the data store.
        /// </summary>
        /// <param name="writer">
        /// The <see cref="ISafeBinaryWriter"/> instance used to write the content.
        /// </param>
        /// <param name="entity">
        /// The <see cref="List{T}"/> of <typeparamref name="T"/> instances to be written.
        /// </param>
        void WriteList(ISafeBinaryWriter writer, List<T> entities);
    }
}