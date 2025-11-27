using Tbp.DataAccess.Bases;

namespace Tbp.DataAccess.Entities
{
    /// <summary>
    /// Represents a record containing a line of text for a commentary entry.
    /// </summary>
    public sealed class CommentaryEntryTextEntity : EntityBase<CommentaryEntryTextEntity>
    {
        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><b>true</b> to release both managed and unmanaged resources;
        /// <b>false</b> to release only unmanaged resources.</param>
        protected override void Dispose(bool disposing)
        {
            Text = null;
            base.Dispose(disposing);
        }

        /// <summary>
        /// Gets or sets the ID of the parent commentary entry.
        /// </summary>
        /// <value>
        /// An integer representing the unique identifier of the commentary entry.
        /// </value>
        public int CommentaryEntryId {get;set;}

        /// <summary>
        /// Gets or sets the ordinal index of the line of text.
        /// </summary>
        /// <value>
        /// An integer indicating the order in which the text is placed within the commentary.
        /// </value>
        public int OrdinalIndex { get; set; }

        /// <summary>
        /// Gets or sets the text content.
        /// </summary>
        /// <value>
        /// A string containing the text content.
        /// </value>
        public string? Text { get; set; } = string.Empty;

        /// <summary>
        /// Copies the data values from the specified source instance.
        /// </summary>
        /// <param name="source">
        /// The source <see cref="CommentaryEntryTextEntity" /> instance to read the values from.
        /// </param>
        public override void CopyFrom(CommentaryEntryTextEntity source)
        {
            Id = source.Id;
            CommentaryEntryId = source.CommentaryEntryId;
            OrdinalIndex = source.OrdinalIndex;
            Text = source.Text;
        }
    }
}
