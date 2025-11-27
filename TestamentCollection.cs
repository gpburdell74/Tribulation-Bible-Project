using Adaptive.Intelligence.Shared;
using Tbp.DataAccess;
using Tbp.DataAccess.Entities;
using Tbp.DataAccess.Services;

namespace Tbp.Model
{
    /// <summary>
    /// Contains and manages a list of <b>Testament</b> objects.
    /// </summary>
    /// <seealso cref="AdaptiveCollectionBase{T}" />
    /// <seealso cref="Testament"/>
    public sealed class TestamentCollection : ModelCollectionBase<Testament, TestamentEntity, TestamentDataAccess>
    {
        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="TestamentCollection"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public TestamentCollection() : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TestamentCollection"/> class.
        /// </summary>
        /// <param name="sourceData">
        /// An <see cref="IEnumerable{T}"/> list of <see cref="TestamentEntity"/> instances.
        /// </param>
        public TestamentCollection(IEnumerable<TestamentEntity>? sourceData) : base()
        {
            if (sourceData != null)
            {
                foreach (TestamentEntity entity in sourceData)
                {
                    Testament newTestament = new Testament(entity);
                    Add(newTestament);
                    newTestament.LoadBooks();
                }
            }
        }
        #endregion

        #region Protected Method Overrides
        /// <summary>
        /// Creates and returns the reference to the data access instance to use.
        /// </summary>
        /// <returns>
        /// An instance of <see cref="TestamentDataAccess"/> used for data access operations.
        /// </returns>
        protected override TestamentDataAccess CreateDataAccessReference()
        {
            return TbpServices.DataAccessService!.TestamentService!;
        }
        #endregion

        #region Public Methods / Functions
        /// <summary>
        /// Loads the content of the collection.
        /// </summary>
        public void Load()
        {
            Clear();
            List<TestamentEntity> entityList = DataAccess.GetAll();
            Add(new Testament(entityList[0]));
            Add(new Testament(entityList[1]));

            this[0].LoadBooks();
            this[1].LoadBooks();
        }
        #endregion
    }
}
