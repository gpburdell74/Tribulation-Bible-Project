using Tbp.DataAccess.IO;

namespace Tbp.DataAccess.Entities.Tables
{
    /// <summary>
    /// Represents and manages a table of <see cref="TranslationEntity"/> records.
    /// </summary>
    /// <seealso cref="TableBase{T}" />
    public sealed class TranslationTable : TableBase<TranslationEntity, TranslationEntityReaderWriter>
    {
        /// <summary>
        /// Creates the reader/writer instance used to read data or write data.
        /// </summary>
        /// <returns>
        /// An instance of <see cref="TranslationEntityReaderWriter"/> used to read from or
        /// write to a data source.
        /// </returns>
        protected override TranslationEntityReaderWriter CreateReaderWriter()
        {
            return new TranslationEntityReaderWriter();
        }
    }
}
