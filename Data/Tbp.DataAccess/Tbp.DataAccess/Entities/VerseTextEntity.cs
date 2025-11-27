using Tbp.DataAccess.Bases;

namespace Tbp.DataAccess.Entities
{
    /// <summary>
    /// Represents a record defining the text of a verse.
    /// </summary>
    /// <seealso cref="EntityBase" />
    public sealed class VerseTextEntity : EntityBase<VerseTextEntity>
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
        /// Gets or sets the text of the verse.
        /// </summary>
        /// <value>
        /// A string containing the text of the verse.
        /// </value>
        public string? Text { get; set; }

        /// <summary>
        /// Gets or sets the ID of the translation the text belongs to.
        /// </summary>
        /// <value>
        /// An integer representing the unique ID of the translation.
        /// </value>
        public int TranslationId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the verse record.
        /// </summary>
        /// <value>
        /// An integer representing the unique ID of the verse.
        /// </value>
        public int VerseId { get; set; }

        /// <summary>
        /// Copies the data values from the specified source instance.
        /// </summary>
        /// <param name="source">
        /// The source <see cref="VerseTextEntity" /> instance to read the values from.
        /// </param>
        public override void CopyFrom(VerseTextEntity source)
        {
            Id = source.Id;
            Text = source.Text;
            TranslationId = source.TranslationId;
            VerseId = source.VerseId;
        }
    }
}
