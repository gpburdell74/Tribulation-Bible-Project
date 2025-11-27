using Tbp.DataAccess.Entities;
using Tbp.DataAccess.Entities.Tables;
using Tbp.DataAccess.IO;

namespace Tbp.DataAccess;

/// <summary>
/// Provides the methods and functions for creating and manipulating <see cref="VerseEntity"/> records.
/// </summary>
/// <seealso cref="DisposableObjectBase" />
public sealed class VerseDataAccess : DataAccessBase<VerseTable, VerseEntity, VerseEntityReaderWriter>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="VerseDataAccess"/> class.
    /// </summary>
    /// <param name="db">
    /// The reference to the <see cref="BibleEntityDatabase"/> in-memory database instance.
    /// </param>
    public VerseDataAccess(BibleEntityDatabase db) : base(db, db.Verses)
    {
    }

    /// <summary>
    /// Creates the empty verses for translation asynchronous.
    /// </summary>
    /// <param name="newTranslationId">The new translation identifier.</param>
    public async Task CreateEmptyVersesForTranslationAsync(int newTranslationId)
    {
        await Task.Yield();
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
        if (DataTable == null)
            return null;
        else
            return DataTable.LoadVersesForChapter(chapterId);
    }
}
