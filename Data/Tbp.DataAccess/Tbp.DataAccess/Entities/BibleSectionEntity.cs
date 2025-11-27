using Tbp.DataAccess.Bases;

namespace Tbp.DataAccess.Entities
{
    /// <summary>
    /// Represents a record defining a section in the Bible.
    /// </summary>
    /// <seealso cref="EntityBase" />
    public sealed class BibleSectionEntity : EntityBase<BibleSectionEntity>
    {
        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><b>true</b> to release both managed and unmanaged resources;
        /// <b>false</b> to release only unmanaged resources.</param>
        protected override void Dispose(bool disposing)
        {
            SectionName = null;
            base.Dispose(disposing);
        }
        /// <summary>
        /// Gets or sets the name of the section.
        /// </summary>
        /// <value>
        /// A string containing the name of the section.
        /// </value>
        public string? SectionName { get; set; } = string.Empty;

        /// <summary>
        /// Copies the data values from the specified source instance.
        /// </summary>
        /// <param name="source">
        /// The source <see cref="BibleSectionEntity" /> instance to read the values from.
        /// </param>
        public override void CopyFrom(BibleSectionEntity source)
        {
            Id = source.Id;
            SectionName = source.SectionName;
        }
    }
}
