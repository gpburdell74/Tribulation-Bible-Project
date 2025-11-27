using Tbp.DataAccess.IO;

namespace Tbp.DataAccess.Entities.Tables
{
    /// <summary>
    /// Represents and manages a table of <see cref="BibleSectionBookEntity"/> records.
    /// </summary>
    /// <seealso cref="TableBase{T}" />
    public sealed class BibleSectionBookTable : TableBase<BibleSectionBookEntity, BibleSectionBookEntityReaderWriter>
    {
        /// <summary>
        /// Creates the reader/writer instance used to read data or write data.
        /// </summary>
        /// <returns>
        /// An instance of <see cref="BibleSectionBookEntityReaderWriter"/> used to read from or
        /// write to a data source.
        /// </returns>
        protected override BibleSectionBookEntityReaderWriter CreateReaderWriter()
        {
            return new BibleSectionBookEntityReaderWriter();
        }
    }
}
