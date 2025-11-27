using Tbp.DataAccess.Entities;
using Tbp.DataAccess.Entities.Tables;
using Tbp.DataAccess.IO;

namespace Tbp.DataAccess;

/// <summary>
/// Provides the methods and functions for creating and manipulating <see cref="TestamentEntity"/> records.
/// </summary>
/// <seealso cref="DisposableObjectBase" />
public sealed class TestamentDataAccess : DataAccessBase<TestamentTable, TestamentEntity, TestamentEntityReaderWriter>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TestamentDataAccess"/> class.
    /// </summary>
    /// <param name="db">
    /// The reference to the <see cref="BibleEntityDatabase"/> in-memory database instance.
    /// </param>
    public TestamentDataAccess(BibleEntityDatabase db) : base(db, db.Testaments)
    {
    }
}
