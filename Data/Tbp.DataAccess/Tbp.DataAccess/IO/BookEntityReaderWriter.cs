using Adaptive.Intelligence.Shared.IO;
using Tbp.DataAccess.Entities;

namespace Tbp.DataAccess.IO
{
    /// <summary>
    /// Provides the reader/writer methods and functions for <see cref="BookEntity"/> records.
    /// </summary>
    /// <seealso cref="IDisposable" />
    public class BookEntityReaderWriter : ReaderWriterBase<BookEntity>
    {
        /// <summary>
        /// Reads the fields from the data source into the specified object instance.
        /// </summary>
        /// <param name="reader">
        /// The <see cref="ISafeBinaryReader" /> instance used to read the data.
        /// </param>
        /// <param name="newRecord">
        /// The new entity/record instance of <see cref="BookEntity"/> to be populated.
        /// </param>
        protected override void ReadFields(ISafeBinaryReader reader, BookEntity newRecord)
        {
            newRecord.Id = reader.ReadInt32();
            newRecord.Abbreviation = reader.ReadNullableString();
            newRecord.Author = reader.ReadNullableString();
            newRecord.Description = reader.ReadNullableString();
            newRecord.Name = reader.ReadNullableString();
            newRecord.OrdinalIndex = reader.ReadInt32();
            newRecord.OriginalName = reader.ReadNullableString();
            newRecord.TestamentId = reader.ReadInt32();
            newRecord.TestamentOrdinalIndex = reader.ReadInt32();
        }

        /// <summary>
        /// Writes the fields to the data source from the specified object instance.
        /// </summary>
        /// <param name="writer">
        /// The <see cref="ISafeBinaryReader" /> instance used to write the data.
        /// </param>
        /// <param name="record">
        /// The <see cref="BookEntity"/> entity whose contents are to be written.
        /// </param>
        protected override void WriteFields(ISafeBinaryWriter writer, BookEntity record)
        {
            writer.Write(record.Id);
            writer.WriteNullable(record.Abbreviation);
            writer.WriteNullable(record.Author);
            writer.WriteNullable(record.Description);
            writer.WriteNullable(record.Name);
            writer.Write(record.OrdinalIndex);
            writer.WriteNullable(record.OriginalName);
            writer.Write(record.TestamentId);
            writer.Write(record.TestamentOrdinalIndex);
        }
    }
}
