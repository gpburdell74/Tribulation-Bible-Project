using System.Linq;
using Tbp.DataAccess.IO;

namespace Tbp.DataAccess.Entities.Tables
{
    /// <summary>
    /// Represents and manages a table of <see cref="ChapterEntity"/> records.
    /// </summary>
    /// <seealso cref="TableBase{T}" />
    public sealed class ChapterTable : TableBase<ChapterEntity, ChapterEntityReaderWriter>
    {
        /// <summary>
        /// Gets the chapter for the specified number in the specified book.
        /// </summary>
        /// <param name="bookId">
        /// An integer indicating the ID of the book that contains the chapter.
        /// </param>
        /// <param name="chapterNumber">
        /// An integer specifying the chapter number.  Ths is NOT the ID value of the chapter record.
        /// </param>
        /// <returns>
        /// The <see cref="ChapterEntity"/> that was queried for, or <b>null</b> if not found.
        /// </returns>
        public ChapterEntity? GetByNumber(int bookId, int chapterNumber)
        {
            return TableData.FirstOrDefault<ChapterEntity>(record => record.BookId == bookId && record.Number == chapterNumber);
        }
        /// <summary>
        /// Creates the reader/writer instance used to read data or write data.
        /// </summary>
        /// <returns>
        /// An instance of <see cref="ChapterEntityReaderWriter"/> used to read from or
        /// write to a data source.
        /// </returns>
        protected override ChapterEntityReaderWriter CreateReaderWriter()
        {
            return new ChapterEntityReaderWriter();
        }

        /// <summary>
        /// Loads the list of chapters for the specified book.
        /// </summary>
        /// <param name="bookId">
        /// An integer containing the ID for the book to query for.
        /// </param>
        /// <returns>
        /// A <see cref="List{T}"/> of <see cref="ChapterEntity"/> instances if successful;
        /// otherwise, returns <b>null</b>.
        /// </returns>
        public List<ChapterEntity> LoadChaptersForBook(int bookId)
        {
            List<ChapterEntity> list;

            if (TableData != null)
            {
                list = TableData.Where<ChapterEntity>(record => record.BookId == bookId)
                    .OrderBy(record => record.Number)
                    .ToList();
            }
            else
            {
                list = new List<ChapterEntity>();
            }
            return list;
        }
    }
}

