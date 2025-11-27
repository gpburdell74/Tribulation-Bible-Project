using Tbp.DataAccess.IO;

namespace Tbp.DataAccess.Entities.Tables
{
    /// <summary>
    /// Represents and manages a table of <see cref="CommentaryEntryTextEntity"/> records.
    /// </summary>
    /// <seealso cref="TableBase{T}" />
    public sealed class CommentaryEntryTextTable : TableBase<CommentaryEntryTextEntity, CommentaryEntryTextEntityReaderWriter>
    {
        /// <summary>
        /// Creates the reader/writer instance used to read data or write data.
        /// </summary>
        /// <returns>
        /// An instance of <see cref="CommentaryEntryTextEntityReaderWriter"/> used to read from or
        /// write to a data source.
        /// </returns>
        protected override CommentaryEntryTextEntityReaderWriter CreateReaderWriter()
        {
            return new CommentaryEntryTextEntityReaderWriter();
        }
    }
}
