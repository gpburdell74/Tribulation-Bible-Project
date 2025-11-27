using Tbp.DataAccess.Bases;

namespace Tbp.DataAccess.Entities
{
    /// <summary>
    /// Represents a record that defines a relationship between a commentary entry and a specific verse.
    /// </summary>
    public sealed class CommentaryEntryVerseEntity : EntityBase<CommentaryEntryVerseEntity>
    {
        /// <summary>
        /// Gets or sets the unique identifier for the commentary entry.
        /// </summary>
        /// <value>
        /// An integer representing the unique ID of the commentary entry.
        /// </value>
        public int CommentaryEntryId { get; set; }

        /// <summary>
        /// Gets or sets the ordinal index value.
        /// </summary>
        /// <value>
        /// An integer specifying the order.
        /// </value>
        public int OrdinalIndex { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier for the verse.
        /// </summary>
        /// <value>
        /// An integer representing the unique ID of the verse.
        /// </value>
        public int VerseId { get; set; }

        /// <summary>
        /// Copies the data values from the specified source instance.
        /// </summary>
        /// <param name="source">
        /// The source <see cref="BibleSectionEntity" /> instance to read the values from.
        /// </param>
        public override void CopyFrom(CommentaryEntryVerseEntity source)
        {
            Id = source.Id;
            CommentaryEntryId = source.CommentaryEntryId;
            OrdinalIndex = source.OrdinalIndex;
            VerseId = source.VerseId;
        }
    }
}
