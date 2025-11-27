using Tbp.DataAccess.Bases;

namespace Tbp.DataAccess.Entities
{
    /// <summary>
    /// Represents a record defining a commentary content.
    /// </summary>
    /// <seealso cref="EntityBase" />
    public sealed class CommentaryEntity : EntityBase<CommentaryEntity>
    {
        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><b>true</b> to release both managed and unmanaged resources;
        /// <b>false</b> to release only unmanaged resources.</param>
        protected override void Dispose(bool disposing)
        {
            Author = null;
            Name = null;
            Source = null;
            base.Dispose(disposing);
        }

        /// <summary>
        /// Gets or sets the name of the author of the commentary.
        /// </summary>
        /// <value>
        /// A string containing the name value.
        /// </value>
        public string? Author { get; set; }

        /// <summary>
        /// Gets or sets the estimated year of publication.
        /// </summary>
        /// <value>
        /// An integer indicating the year value.
        /// </value>
        public int EstimatedYear { get; set; }

        /// <summary>
        /// Gets or sets the name of the commentary.
        /// </summary>
        /// <value>
        /// A string containing the name value.
        /// </value>
        public string? Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the source of the commentary.
        /// </summary>
        /// <value>
        /// A string containing the source name or description.
        /// </value>
        public string? Source { get; set; } = string.Empty;

        /// <summary>
        /// Copies the data values from the specified source instance.
        /// </summary>
        /// <param name="source">
        /// The source <see cref="CommentaryEntity" /> instance to read the values from.
        /// </param>
        public override void CopyFrom(CommentaryEntity source)
        {
            Id = source.Id;
            Author = source.Author;
            EstimatedYear = source.EstimatedYear;
            Name = source.Name;
            Source = source.Source;
        }

    }
}
