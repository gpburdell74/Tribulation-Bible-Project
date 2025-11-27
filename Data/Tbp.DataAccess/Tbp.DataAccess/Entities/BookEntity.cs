using Tbp.DataAccess.Bases;

namespace Tbp.DataAccess.Entities
{
    /// <summary>
    /// Represents a record defining a book of the Bible.
    /// </summary>
    /// <seealso cref="EntityBase{T}" />
    public sealed class BookEntity : EntityBase<BookEntity>
    {
        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><b>true</b> to release both managed and unmanaged resources;
        /// <b>false</b> to release only unmanaged resources.</param>
        protected override void Dispose(bool disposing)
        {
            Author = null;
            Abbreviation = null;
            Description = null;
            Name = null;
            OriginalName = null;

            base.Dispose(disposing);
        }

        /// <summary>
        /// Gets or sets the name or description of the author(s).
        /// </summary>
        /// <value>
        /// A string containing the author or author's names, if available.
        /// </value>
        public string? Author { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the abbreviation for the book.
        /// </summary>
        /// <value>
        /// A string containing the abbreviation.
        /// </value>
        public string? Abbreviation { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the description of the book.
        /// </summary>
        /// <value>
        /// A string containing the description.
        /// </value>
        public string? Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the book (commonly used in English).
        /// </summary>
        /// <value>
        /// A string containing the name value.
        /// </value>
        public string? Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the ordinal index of the book in the Bible.
        /// </summary>
        /// <value>
        /// An integer indicating the absolute ordinal index (1  - 66).
        /// </value>
        public int OrdinalIndex { get; set; }

        /// <summary>
        /// Gets or sets the text specifying the original language name of the book, if available.
        /// </summary>
        /// <value>
        /// A string containing the original name.
        /// </value>
        public string? OriginalName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the ID of the testament to which the book belongs.
        /// </summary>
        /// <value>
        /// An integer containing the ID value.
        /// </value>
        public int TestamentId { get; set; }

        /// <summary>
        /// Gets or sets the ordinal index of the book within its Testament section.
        /// </summary>
        /// <value>
        /// An integer indicating the index value.
        /// </value>
        public int TestamentOrdinalIndex { get; set; }

        /// <summary>
        /// Copies the data values from the specified source instance.
        /// </summary>
        /// <param name="source">
        /// The source <see cref="BookEntity"/> instance to read the values from.
        /// </param>
        public override void CopyFrom(BookEntity source)
        {
            Abbreviation = source.Abbreviation;
            Author = source.Author;
            Description = source.Description;
            Name = source.Name;
            OrdinalIndex = source.OrdinalIndex;
            OriginalName = source.OriginalName;
            TestamentId = source.TestamentId;
            TestamentOrdinalIndex = source.TestamentOrdinalIndex;
        }
    }
}
