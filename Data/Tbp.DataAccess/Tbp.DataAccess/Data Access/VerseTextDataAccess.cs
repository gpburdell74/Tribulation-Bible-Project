using Tbp.DataAccess.Entities;
using Tbp.DataAccess.Entities.Tables;
using Tbp.DataAccess.IO;

namespace Tbp.DataAccess;

/// <summary>
/// Provides the methods and functions for creating and manipulating <see cref="VerseTextEntity"/> records.
/// </summary>
/// <seealso cref="DisposableObjectBase" />
public sealed class VerseTextDataAccess : DataAccessBase<VerseTextTable, VerseTextEntity, VerseTextEntityReaderWriter>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="VerseTextDataAccess"/> class.
    /// </summary>
    /// <param name="db">
    /// The reference to the <see cref="BibleEntityDatabase"/> in-memory database instance.
    /// </param>
    public VerseTextDataAccess(BibleEntityDatabase db) : base(db, db.VerseTexts)
    {
    }

    /// <summary>
    /// Gets entity for the specified translation and verse.
    /// </summary>
    /// <param name="translationid">
    /// An integer containing the ID of the translation to query for.
    /// </param>
    /// <param name="verseId">
    /// An integer containing the ID of the verse to query for.
    /// </param>
    /// <returns>
    /// The matching <see cref="VerseTextEntity"/> instance if found; otherwise,
    /// returns <b>null</b>.
    /// </returns>
    public VerseTextEntity? GetEntityForTranslationAndVerse(int translationId, int versionId)
    {
        return DataTable!.GetForTranslationAndVerse(translationId, versionId);
    }
}
