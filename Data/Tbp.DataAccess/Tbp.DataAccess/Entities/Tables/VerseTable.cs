using System.Linq;
using Tbp.DataAccess.IO;

namespace Tbp.DataAccess.Entities.Tables
{
    /// <summary>
    /// Represents and manages a table of <see cref="VerseEntity"/> records.
    /// </summary>
    /// <seealso cref="TableBase{T}" />
    public sealed class VerseTable : TableBase<VerseEntity, VerseEntityReaderWriter>
    {
        /// <summary>
        /// Gets the verse for the specified number in the specified chapter.
        /// </summary>
        /// <param name="chapterId">
        /// An integer indicating the ID of the chapter that contains the verse.
        /// </param>
        /// <param name="verseNumber">
        /// An integer specifying the verse number.  Ths is NOT the ID value of the verse record.
        /// </param>
        /// <returns>
        /// The <see cref="VerseEntity"/> that was queried for, or <b>null</b> if not found.
        /// </returns>
        public VerseEntity? GetByNumber(int chapterId, int verseNumber)
        {
            return TableData.FirstOrDefault<VerseEntity>(record => record.ChapterId ==chapterId 
            && record.Number == verseNumber);
        }

        /// <summary>
        /// Creates the reader/writer instance used to read data or write data.
        /// </summary>
        /// <returns>
        /// An instance of <see cref="VerseEntityReaderWriter"/> used to read from or
        /// write to a data source.
        /// </returns>
        protected override VerseEntityReaderWriter CreateReaderWriter()
        {
            return new VerseEntityReaderWriter();
        }

        /// <summary>
        /// Loads the list of verses for the specified chapter.
        /// </summary>
        /// <param name="chapterId">
        /// The ID of the chapter record to query for.
        /// </param>
        /// <returns>
        /// A <see cref="List{T}"/> of <see cref="VerseEntity"/> instances if successful;
        /// otherwise, returns <b>null</b>.
        /// </returns>
        public List<VerseEntity>? LoadVersesForChapter(int chapterId)
        {
            List<VerseEntity>? entityList = null;

            if (TableData != null)
            {
                entityList =
                    TableData.Where(x => x.ChapterId == chapterId)
                        .OrderBy(x => x.Number)
                        .ToList();
            }
            return entityList;

        }
    }
}
