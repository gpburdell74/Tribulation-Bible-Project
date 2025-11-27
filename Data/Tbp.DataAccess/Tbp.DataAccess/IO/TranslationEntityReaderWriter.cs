using Adaptive.Intelligence.Shared.IO;
using System.Xml.Linq;
using Tbp.DataAccess.Entities;

namespace Tbp.DataAccess.IO
{
    /// <summary>
    /// Provides the reader/writer methods and functions for <see cref="TranslationEntity"/> records.
    /// </summary>
    /// <seealso cref="IDisposable" />
    public class TranslationEntityReaderWriter : ReaderWriterBase<TranslationEntity>
    {
        /// <summary>
        /// Reads the fields from the data source into the specified object instance.
        /// </summary>
        /// <param name="reader">
        /// The <see cref="ISafeBinaryReader" /> instance used to read the data.
        /// </param>
        /// <param name="newRecord">
        /// The new entity/record instance of <see cref="TranslationEntity"/> to be populated.
        /// </param>
        protected override void ReadFields(ISafeBinaryReader reader, TranslationEntity newRecord)
        {
            newRecord.Id = reader.ReadInt32();
            newRecord.Abbreviation = reader.ReadNullableString();
            newRecord.Description = reader.ReadNullableString();
            newRecord.Name = reader.ReadNullableString();
            newRecord.PrimaryAuthor = reader.ReadNullableString();
            newRecord.Source = reader.ReadNullableString();
        }

        /// <summary>
        /// Writes the fields to the data source from the specified object instance.
        /// </summary>
        /// <param name="writer">
        /// The <see cref="ISafeBinaryReader" /> instance used to write the data.
        /// </param>
        /// <param name="record">
        /// The <see cref="TranslationEntity"/> entity whose contents are to be written.
        /// </param>
        protected override void WriteFields(ISafeBinaryWriter writer, TranslationEntity record)
        {
            writer.Write(record.Id);
            writer.WriteNullable(record.Abbreviation);
            writer.WriteNullable(record.Description);
            writer.WriteNullable(record.Name);
            writer.WriteNullable(record.PrimaryAuthor);
            writer.WriteNullable(record.Source);
        }
    }
}
