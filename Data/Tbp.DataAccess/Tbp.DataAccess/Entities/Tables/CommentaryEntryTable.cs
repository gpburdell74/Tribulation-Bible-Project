using Tbp.DataAccess.IO;

namespace Tbp.DataAccess.Entities.Tables
{
    /// <summary>
    /// Represents and manages a table of <see cref="CommentaryEntryEntity"/> records.
    /// </summary>
    /// <seealso cref="TableBase{T}" />
    public sealed class CommentaryEntryTable : TableBase<CommentaryEntryEntity, CommentaryEntryEntityReaderWriter>
    {
        /// <summary>
        /// Creates the reader/writer instance used to read data or write data.
        /// </summary>
        /// <returns>
        /// An instance of <see cref="CommentaryEntryEntityReaderWriter"/> used to read from or
        /// write to a data source.
        /// </returns>
        protected override CommentaryEntryEntityReaderWriter CreateReaderWriter()
        {
            return new CommentaryEntryEntityReaderWriter();
        }
    }
}
