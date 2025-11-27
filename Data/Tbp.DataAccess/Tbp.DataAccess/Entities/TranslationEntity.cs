using Tbp.DataAccess.Bases;

namespace Tbp.DataAccess.Entities
{
    /// <summary>
    /// Represents a record defining a specific Bible translation.
    /// </summary>
    /// <seealso cref="EntityBase" />
    public sealed class TranslationEntity : EntityBase<TranslationEntity>
    {
        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><b>true</b> to release both managed and unmanaged resources;
        /// <b>false</b> to release only unmanaged resources.</param>
        protected override void Dispose(bool disposing)
        {
            Abbreviation = null;
            Description = null;
            Name = null;
            PrimaryAuthor = null;
            Source = null;
            base.Dispose(disposing);
        }

        /// <summary>
        /// Gets or sets the abbreviation for the translation.
        /// </summary>
        /// <value>
        /// A string containing the abbreviation value.
        /// </value>
        public string? Abbreviation { get; set; }

        /// <summary>
        /// Gets or sets the description text.
        /// </summary>
        /// <value>
        /// A string containing the description.
        /// </value>
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the name of the translation.
        /// </summary>
        /// <value>
        /// A string containing the name value.
        /// </value>
        public string? Name { get; set; }

        /// <summary>
        /// Gets or sets the name of the primary author / translator.
        /// </summary>
        /// <value>
        /// A string containing the name value.
        /// </value>
        public string? PrimaryAuthor { get; set; }

        /// <summary>
        /// Gets or sets the name of the primary source, if provided.
        /// </summary>
        /// <value>
        /// A string containing the name value.
        /// </value>
        public string? Source { get; set; }

        /// <summary>
        /// Copies the data values from the specified source instance.
        /// </summary>
        /// <param name="source">
        /// The source <see cref="TranslationEntity" /> instance to read the values from.
        /// </param>
        public override void CopyFrom(TranslationEntity source)
        {
            Id = source.Id;
            Abbreviation = source.Abbreviation;
            Description = source.Description;
            Name = source.Name;
            PrimaryAuthor = source.PrimaryAuthor;
            Source = source.Source;
        }
    }
}
