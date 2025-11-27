using Tbp.DataAccess.Entities;
using Tbp.DataAccess.Entities.Tables;
using Tbp.DataAccess.IO;

namespace Tbp.DataAccess;

/// <summary>
/// Provides the methods and functions for creating and manipulating <see cref="BookEntity"/> records.
/// </summary>
/// <seealso cref="DisposableObjectBase" />
public sealed class BookDataAccess : DataAccessBase<BookTable, BookEntity, BookEntityReaderWriter>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BookDataAccess"/> class.
    /// </summary>
    /// <param name="db">
    /// The reference to the <see cref="BibleEntityDatabase"/> in-memory database instance.
    /// </param>
    public BookDataAccess(BibleEntityDatabase db) : base(db, db.Books)
    {
    }

    public List<BookEntity> LoadBooks()
    {
        return DataTable!.LoadBooks();
    }

    public List<BookEntity> LoadBooksForTestament(int testamentId)
    {
        return DataTable!.LoadBooksForTestament(testamentId);
    }
}
