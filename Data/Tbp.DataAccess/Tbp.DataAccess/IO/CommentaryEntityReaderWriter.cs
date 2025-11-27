using Adaptive.Intelligence.Shared.IO;
using Tbp.DataAccess.Entities;

namespace Tbp.DataAccess.IO
{
    /// <summary>
    /// Provides the reader/writer methods and functions for <see cref="CommentaryEntity"/> records.
    /// </summary>
    /// <seealso cref="IDisposable" />
    public class CommentaryEntityReaderWriter : ReaderWriterBase<CommentaryEntity>
    {
        /// <summary>
        /// Reads the fields from the data source into the specified object instance.
        /// </summary>
        /// <param name="reader">
        /// The <see cref="ISafeBinaryReader" /> instance used to read the data.
        /// </param>
        /// <param name="newRecord">
        /// The new entity/record instance of <see cref="CommentaryEntity"/> to be populated.
        /// </param>
        protected override void ReadFields(ISafeBinaryReader reader, CommentaryEntity newRecord)
        {
            newRecord.Id = reader.ReadInt32();
            newRecord.Name = reader.ReadString();
            newRecord.Author = reader.ReadNullableString();
            newRecord.Source = reader.ReadNullableString();
            newRecord.EstimatedYear = reader.ReadInt32();
        }

        /// <summary>
        /// Writes the fields to the data source from the specified object instance.
        /// </summary>
        /// <param name="writer">
        /// The <see cref="ISafeBinaryReader" /> instance used to write the data.
        /// </param>
        /// <param name="record">
        /// The <see cref="CommentaryEntity"/> entity whose contents are to be written.
        /// </param>
        protected override void WriteFields(ISafeBinaryWriter writer, CommentaryEntity record)
        {
            writer.Write(record.Id);
            writer.Write(record.Name);
            writer.WriteNullable(record.Author);
            writer.WriteNullable(record.Source);
            writer.Write(record.EstimatedYear);
        }
    }
}
