using Tbp.DataAccess.Entities;
using Tbp.DataAccess.Entities.Tables;
using Tbp.DataAccess.IO;

namespace Tbp.DataAccess;

/// <summary>
/// Provides the methods and functions for creating and manipulating <see cref="ChapterEntity"/> records.
/// </summary>
/// <seealso cref="DisposableObjectBase" />
public sealed class ChapterDataAccess : DataAccessBase<ChapterTable, ChapterEntity, ChapterEntityReaderWriter>
{
    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="ChapterDataAccess"/> class.
    /// </summary>
    /// <param name="db">
    /// The reference to the <see cref="BibleEntityDatabase"/> in-memory database instance.
    /// </param>
    public ChapterDataAccess(BibleEntityDatabase db) : base(db, db.Chapters)
    {
    }
    #endregion

    #region Public Methods / Functions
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
        if (DataTable == null)
            return new List<ChapterEntity>();
        else
            return DataTable.LoadChaptersForBook(bookId);
    }
    #endregion
}
