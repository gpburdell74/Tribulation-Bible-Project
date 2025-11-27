using System.Linq;
using Tbp.DataAccess.IO;

namespace Tbp.DataAccess.Entities.Tables
{
    /// <summary>
    /// Represents and manages a table of <see cref="BookEntity"/> records.
    /// </summary>
    /// <seealso cref="TableBase{T}" />
    public sealed class BookTable : TableBase<BookEntity, BookEntityReaderWriter>
    {
        /// <summary>
        /// Gets the Book entity record for the specified name value.
        /// </summary>
        /// <param name="nameValue">
        /// A string containing the name value to query for.
        /// </param>
        /// <returns>
        /// The matching <see cref="BookEntity"/> if present; otherwise, returns <b>null</b>.
        /// </returns>
        public BookEntity? GetByName(string? nameValue)
        {
            // Query by name.

            BookEntity? record = null;

            if (TableData != null)
            {
                record = TableData.FirstOrDefault<BookEntity>(x =>
                        string.Equals(x.Name, nameValue, StringComparison.OrdinalIgnoreCase));
            }
            return record;
        }

        /// <summary>
        /// Creates the reader/writer instance used to read data or write data.
        /// </summary>
        /// <returns>
        /// An instance of <see cref="BookEntityReaderWriter"/> used to read from or
        /// write to a data source.
        /// </returns>
        protected override BookEntityReaderWriter CreateReaderWriter()
        {
            return new BookEntityReaderWriter();
        }

        public List<BookEntity> LoadBooks()
        {
            return 
            TableData!.OrderBy(x => x.TestamentId)
                .OrderBy(x => x.OrdinalIndex)
                .ToList();
        }

        public List<BookEntity> LoadBooksForTestament(int testamentId)
        {
            return
            TableData!.Where(x => x.TestamentId == testamentId)
                .OrderBy(x => x.OrdinalIndex)
                .ToList();

        }
    }
}
