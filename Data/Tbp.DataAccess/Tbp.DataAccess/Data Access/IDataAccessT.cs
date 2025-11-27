using Tbp.DataAccess.Bases;

namespace Tbp.DataAccess;

/// <summary>
/// Provides the signature definition for a basic data access class for the specified entity type.
/// </summary>
/// <typeparam name="E">
/// The data type of the entity.
/// </typeparam>
public interface IDataAccess<E> : IDisposable
    where E : EntityBase<E>
{
    /// <summary>
    /// Gets a list of all the entities.
    /// </summary>
    /// <returns>
    /// A <see cref="List{E}"/> of <typeparamref name="E"/> instances.
    /// </returns>
    List<E> GetAll();

    /// <summary>
    /// Gets the reference to the entity instance with the specified ID value.
    /// </summary>
    /// <param name="id">
    /// An integer containing the ID value of the record to query for.
    /// </param>
    /// <returns>
    /// The instance of <typeparamref name="E"/>, or <b>null</b> if not found.
    /// </returns>
    E? GetById(int id);

    /// <summary>
    /// Deletes the entity record with the specified ID value.
    /// </summary>
    /// <param name="id">
    /// An integer specifying the ID value to query for.
    /// </param>
    /// <returns>
    /// <b>true</b> if the operation is successful; otherwise, returns <b>false</b>.
    /// </returns>
    bool Delete(int id);

    /// <summary>
    /// Inserts or updates the entity record.
    /// </summary>
    /// <param name="record">
    /// The <typeparamref name="E"> entity to be saved.
    /// </param>
    /// <returns>
    /// <b>true</b> if the operation is successful; otherwise, returns <b>false</b>.
    /// </returns>
    bool Save(E record);
}