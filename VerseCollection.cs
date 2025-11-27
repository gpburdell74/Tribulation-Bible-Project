using Adaptive.Intelligence.Shared;
using Tbp.DataAccess;
using Tbp.DataAccess.Entities;
using Tbp.DataAccess.Services;

namespace Tbp.Model
{
    /// <summary>
    /// Contains and manages a list of <b>Verse</b> objects.
    /// </summary>
    /// <seealso cref="AdaptiveCollectionBase{T}" />
    /// <seealso cref="Verse"/>
    public sealed class VerseCollection : ModelCollectionBase<Verse, VerseEntity, VerseDataAccess>
    {
        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="VerseCollection"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public VerseCollection() : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VerseCollection"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public VerseCollection(IEnumerable<VerseEntity> sourceList) : base()
        {
            foreach(var entity in sourceList)
            {
                Add(new Verse(entity));
            }
        }
        #endregion

        #region Public Methods / Functions
        /// <summary>
        /// Loads the list of verses for the specified chapter.
        /// </summary>
        /// <param name="chapterId">
        /// An integer containing the ID of the chapter record (not the chapter number).
        /// </param>
        public void Load(int chapterId)
        {
            Clear();
            var sourceList = DataAccess.LoadVersesForChapter(chapterId);
            if (sourceList != null)
            {
                foreach (var entity in sourceList)
                {
                    Verse verse = new Verse(entity);
                    Add(verse);
                }
            }
        }

        #endregion

        #region Protected Method Overrides
        /// <summary>
        /// Creates and returns the reference to the data access instance to use.
        /// </summary>
        /// <returns>
        /// An instance of <see cref="VerseDataAccess"/> used for data access operations.
        /// </returns>
        protected override VerseDataAccess CreateDataAccessReference()
        {
            if (TbpServices.DataAccessService == null || TbpServices.DataAccessService.VerseService == null)
                throw new InvalidOperationException("The data access service has not been initialized.");

            return TbpServices.DataAccessService.VerseService;
        }
        #endregion
    }
} 