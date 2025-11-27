using Adaptive.Intelligence.Shared;

namespace Tbp.DataAccess.Bases
{
    /// <summary>
    /// Provides the base definition for a data entity class.
    /// </summary>
    /// <typeparam name="T">
    /// The data type of the implementation instance.
    /// </typeparam>
    /// <seealso cref="DisposableObjectBase" />
    public abstract class EntityBase<T> : DisposableObjectBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EntityBase"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        protected EntityBase()
        {
            Id = IdGenerator.Next();
        }

        /// <summary>
        /// Gets or sets the unique ID value assigned to the object instance.
        /// </summary>
        /// <value>
        /// An integer value containing the unique object ID.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Copies the data values from the specified source instance.
        /// </summary>
        /// <param name="source">
        /// The source <typeparamref name="T"/> instance to read the values from.
        /// </param>
        public abstract void CopyFrom(T source);
    }
}
