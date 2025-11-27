using Tbp.DataAccess.IO;

namespace Tbp.DataAccess.Entities.Tables
{
    /// <summary>
    /// Represents and manages a table of <see cref="CommentaryEntryVerseEntity"/> records.
    /// </summary>
    /// <seealso cref="TableBase{T}" />
    public sealed class CommentaryEntryVerseTable : TableBase<CommentaryEntryVerseEntity, CommentaryEntryVerseEntityReaderWriter>
    {
        /// <summary>
        /// Creates the reader/writer instance used to read data or write data.
        /// </summary>
        /// <returns>
        /// An instance of <see cref="CommentaryEntryVerseEntityReaderWriter"/> used to read from or
        /// write to a data source.
        /// </returns>
        protected override CommentaryEntryVerseEntityReaderWriter CreateReaderWriter()
        {
            return new CommentaryEntryVerseEntityReaderWriter();
        }
    }
}
