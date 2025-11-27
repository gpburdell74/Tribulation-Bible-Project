using Adaptive.Intelligence.Shared.IO;
using Tbp.DataAccess.Entities;

namespace Tbp.DataAccess.IO
{
    /// <summary>
    /// Provides the reader/writer methods and functions for <see cref="CommentaryEntryEntity"/> records.
    /// </summary>
    /// <seealso cref="IDisposable" />
    public class CommentaryEntryEntityReaderWriter : ReaderWriterBase<CommentaryEntryEntity>
    {
        /// <summary>
        /// Reads the fields from the data source into the specified object instance.
        /// </summary>
        /// <param name="reader">
        /// The <see cref="ISafeBinaryReader" /> instance used to read the data.
        /// </param>
        /// <param name="newRecord">
        /// The new entity/record instance of <see cref="CommentaryEntryEntity"/> to be populated.
        /// </param>
        protected override void ReadFields(ISafeBinaryReader reader, CommentaryEntryEntity newRecord)
        {
            newRecord.Id = reader.ReadInt32();
            newRecord.CommentaryId = reader.ReadInt32();
        }

        /// <summary>
        /// Writes the fields to the data source from the specified object instance.
        /// </summary>
        /// <param name="writer">
        /// The <see cref="ISafeBinaryReader" /> instance used to write the data.
        /// </param>
        /// <param name="record">
        /// The <see cref="CommentaryEntryEntity"/> entity whose contents are to be written.
        /// </param>
        protected override void WriteFields(ISafeBinaryWriter writer, CommentaryEntryEntity record)
        {
            writer.Write(record.Id);
            writer.Write(record.CommentaryId);
        }
    }
}
