using Adaptive.Intelligence.Shared.IO;
using Tbp.DataAccess.Entities;

namespace Tbp.DataAccess.IO
{
    /// <summary>
    /// Provides the reader/writer methods and functions for <see cref="VerseEntity"/> records.
    /// </summary>
    /// <seealso cref="IDisposable" />
    public class VerseEntityReaderWriter : ReaderWriterBase<VerseEntity>
    {
        /// <summary>
        /// Reads the fields from the data source into the specified object instance.
        /// </summary>
        /// <param name="reader">
        /// The <see cref="ISafeBinaryReader" /> instance used to read the data.
        /// </param>
        /// <param name="newRecord">
        /// The new entity/record instance of <see cref="VerseEntity"/> to be populated.
        /// </param>
        protected override void ReadFields(ISafeBinaryReader reader, VerseEntity newRecord)
        {
            newRecord.Id = reader.ReadInt32();
            newRecord.ChapterId = reader.ReadInt32();
            newRecord.RedLetter = reader.ReadBoolean();
            newRecord.Number = reader.ReadInt32();
        }

        /// <summary>
        /// Writes the fields to the data source from the specified object instance.
        /// </summary>
        /// <param name="writer">
        /// The <see cref="ISafeBinaryReader" /> instance used to write the data.
        /// </param>
        /// <param name="record">
        /// The <see cref="VerseEntity"/> entity whose contents are to be written.
        /// </param>
        protected override void WriteFields(ISafeBinaryWriter writer, VerseEntity record)
        {
            writer.Write(record.Id);
            writer.Write(record.ChapterId);
            writer.Write(record.RedLetter);
            writer.Write(record.Number);
        }
    }
}
