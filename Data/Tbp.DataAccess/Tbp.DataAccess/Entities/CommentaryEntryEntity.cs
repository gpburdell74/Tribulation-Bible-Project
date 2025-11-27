using Tbp.DataAccess.Bases;

namespace Tbp.DataAccess.Entities
{
    /// <summary>
    /// Represents a record defining a single entry within a commentary.
    /// </summary>
    /// <seealso cref="EntityBase" />
    public sealed class CommentaryEntryEntity : EntityBase<CommentaryEntryEntity>
    {
        /// <summary>
        /// Gets or sets the ID of the commentary the entry belongs to.
        /// </summary>
        /// <value>
        /// An integer containing the commentary ID value.
        /// </value>
        public int CommentaryId { get; set; }

        /// <summary>
        /// Copies the data values from the specified source instance.
        /// </summary>
        /// <param name="source">
        /// The source <see cref="CommentaryEntryEntity" /> instance to read the values from.
        /// </param>
        public override void CopyFrom(CommentaryEntryEntity source)
        {
            Id = source.Id;
            CommentaryId = source.CommentaryId;
        }
    }
}
