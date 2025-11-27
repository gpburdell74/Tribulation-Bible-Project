using Adaptive.Intelligence.Shared;
using System.Linq;
using Tbp.DataAccess;
using Tbp.DataAccess.Entities;
using Tbp.DataAccess.Services;

namespace Tbp.Model
{
    /// <summary>
    /// Contains and manages a list of <b>Chapter</b> objects.
    /// </summary>
    /// <seealso cref="AdaptiveCollectionBase{T}" />
    /// <seealso cref="Chapter"/>
    public sealed class ChapterCollection : ModelCollectionBase<Chapter, ChapterEntity, ChapterDataAccess>
    {
        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="ChapterCollection"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public ChapterCollection()
        {
        }
        #endregion

        #region Protected Method Overrides
        /// <summary>
        /// Creates and returns the reference to the data access instance to use.
        /// </summary>
        /// <returns>
        /// An instance of <see cref="ChapterDataAccess"/> used for data access operations.
        /// </returns>
        protected override ChapterDataAccess CreateDataAccessReference()
        {
            return TbpServices.DataAccessService!.ChapterService!;
        }
        #endregion

        #region Public Methods / Functions
        /// <summary>
        /// Gets the reference to the chapter instance for the specified number.
        /// </summary>
        /// <param name="chapterNumber">
        /// An integer containing the chapter number to queyr for.
        /// </param>
        /// <returns>
        /// The reference to the <see cref="Chapter"/> instance if found; otherwise, null.
        /// </returns>
        public Chapter? GetByNumber(int chapterNumber)
        {
            return this.FirstOrDefault(x => x.Number == chapterNumber);
        }
        #endregion
    }
}
