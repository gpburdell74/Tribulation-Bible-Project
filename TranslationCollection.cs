using Adaptive.Intelligence.Shared;
using Tbp.DataAccess;
using Tbp.DataAccess.Entities;
using Tbp.DataAccess.Services;

namespace Tbp.Model
{
    /// <summary>
    /// Contains and manages a list of <b>Translation</b> objects.
    /// </summary>
    /// <seealso cref="AdaptiveCollectionBase{T}" />
    /// <seealso cref="Translation"/>
    public sealed class TranslationCollection : ModelCollectionBase<Translation, TranslationEntity, TranslationDataAccess>
    {
        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="TranslationCollection"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public TranslationCollection() : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TranslationCollection"/> class.
        /// </summary>
        /// <param name="sourceData">
        /// An <see cref="IEnumerable{T}"/> list of <see cref="TranslationEntity"/> instances.
        /// </param>
        public TranslationCollection(IEnumerable<TranslationEntity>? sourceData) : base()
        {
            if (sourceData != null)
            {
                foreach (TranslationEntity entity in sourceData)
                {
                    Add(new Translation(entity));
                }
            }
        }
        #endregion

        #region Protected Method Overrides
        /// <summary>
        /// Creates and returns the reference to the data access instance to use.
        /// </summary>
        /// <returns>
        /// An instance of <see cref="TranslationDataAccess"/> used for data access operations.
        /// </returns>
        protected override TranslationDataAccess CreateDataAccessReference()
        {
            if (TbpServices.DataAccessService == null ||
                TbpServices.DataAccessService.TranslationService == null)
                throw new InvalidOperationException("The data access service has not been initialized.");

            return TbpServices.DataAccessService.TranslationService;
        }
        #endregion
    }
}
