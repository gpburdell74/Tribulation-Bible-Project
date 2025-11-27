using Tbp.DataAccess.Entities;
using Tbp.DataAccess.Entities.Tables;
using Tbp.DataAccess.IO;

namespace Tbp.DataAccess;

/// <summary>
/// Provides the methods and functions for creating and manipulating <see cref="TranslationEntity"/> records.
/// </summary>
/// <seealso cref="DisposableObjectBase" />
public sealed class TranslationDataAccess : DataAccessBase<TranslationTable, TranslationEntity, TranslationEntityReaderWriter>
{
    #region Constructor
    /// <summary>
    /// Initializes a new instance of the <see cref="TranslationDataAccess"/> class.
    /// </summary>
    /// <param name="db">
    /// The reference to the <see cref="BibleEntityDatabase"/> in-memory database instance.
    /// </param>
    public TranslationDataAccess(BibleEntityDatabase db) : base(db, db.Translations)
    {
    }
    #endregion

    #region Public Methods / Functions
    /// <summary>
    /// Adds the new translation entity record.
    /// </summary>
    /// <param name="translation">
    /// The new <see cref="TranslationEntity"/> record to be added.
    /// </param>
    public void AddTranslation(TranslationEntity? translation)
    {
        if (DataTable != null && translation != null)
        {
            DataTable.Insert(translation);
        }
    }

    /// <summary>
    /// Loads the list of translations.
    /// </summary>
    /// <returns>
    /// A <see cref="List{T}"/> of <see cref="TranslationEntity"/> instances.
    /// </returns>
    public List<TranslationEntity> Load()
    {
        if (DataTable == null)
            return new List<TranslationEntity>();
        else
            return DataTable.GetAll();
    }
    #endregion
}
