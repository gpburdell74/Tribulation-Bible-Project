using Tbp.DataAccess.Bases;

namespace Tbp.DataAccess.Entities
{
    /// <summary>
    /// Represents a record linking a book with a section.
    /// </summary>
    /// <seealso cref="EntityBase" />
    public sealed class BibleSectionBookEntity : EntityBase<BibleSectionBookEntity>
    {
        /// <summary>
        /// Gets or sets the ID of the related bible section record.
        /// </summary>
        /// <value>
        /// An integer indicating the ID of the parent bible section record.
        /// </value>
        public int BibleSectionId { get; set; }

        /// <summary>
        /// Gets or sets ID of the related book.
        /// </summary>
        /// <value>
        /// An integer specifying the ID of the book in the section.
        /// </value>
        public int BookId { get; set; }

        /// <summary>
        /// Gets or sets the order in which the book is placed in the section.
        /// </summary>
        /// <value>
        /// An integer containing the ordinal index value.
        /// </value>
        public int OrdinalIndex { get; set; }

        /// <summary>
        /// Copies the data values from the specified source instance.
        /// </summary>
        /// <param name="source">
        /// The source <see cref="BibleSectionBookEntity" /> instance to read the values from.
        /// </param>
        public override void CopyFrom(BibleSectionBookEntity source)
        {
            BibleSectionId = source.BibleSectionId;
            BookId = source.BookId;
            OrdinalIndex = source.OrdinalIndex;
            Id = source.Id;
        }
    }
}
