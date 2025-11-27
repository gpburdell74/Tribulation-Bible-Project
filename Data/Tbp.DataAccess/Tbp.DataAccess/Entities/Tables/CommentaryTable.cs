using Tbp.DataAccess.IO;

namespace Tbp.DataAccess.Entities.Tables
{
    /// <summary>
    /// Represents and manages a table of <see cref="CommentaryEntity"/> records.
    /// </summary>
    /// <seealso cref="TableBase{T}" />
    public sealed class CommentaryTable : TableBase<CommentaryEntity, CommentaryEntityReaderWriter>
    {
        /// <summary>
        /// Creates the reader/writer instance used to read data or write data.
        /// </summary>
        /// <returns>
        /// An instance of <see cref="CommentaryEntityReaderWriter"/> used to read from or
        /// write to a data source.
        /// </returns>
        protected override CommentaryEntityReaderWriter CreateReaderWriter()
        {
            return new CommentaryEntityReaderWriter();
        }
    }
}
