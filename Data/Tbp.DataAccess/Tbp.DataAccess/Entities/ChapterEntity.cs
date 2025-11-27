using Tbp.DataAccess.Bases;

namespace Tbp.DataAccess.Entities
{
    /// <summary>
    /// Represents a record defining a chapter in a book.
    /// </summary>
    /// <seealso cref="EntityBase" />
    public sealed class ChapterEntity : EntityBase<ChapterEntity>
    {
        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><b>true</b> to release both managed and unmanaged resources;
        /// <b>false</b> to release only unmanaged resources.</param>
        protected override void Dispose(bool disposing)
        {
            Description = null;
            base.Dispose(disposing);
        }

        /// <summary>
        /// Gets or sets the ID of the book to which this chapter belongs.
        /// </summary>
        /// <value>
        /// An integer containing the ID value.
        /// </value>
        public int BookId { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// A string containing The description.
        /// </value>
        public string? Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the chapter number.
        /// </summary>
        /// <value>
        /// An integer containing the chapter number.
        /// </value>
        public int Number { get; set; }

        /// <summary>
        /// Copies the data values from the specified source instance.
        /// </summary>
        /// <param name="source">
        /// The source <see cref="ChapterEntity"/> instance to read the values from.
        /// </param>
        public override void CopyFrom(ChapterEntity source)
        {
            Id = source.Id;
            BookId = source.BookId;
            Description = source.Description;
            Number = source.Number;
        }
    }
}
