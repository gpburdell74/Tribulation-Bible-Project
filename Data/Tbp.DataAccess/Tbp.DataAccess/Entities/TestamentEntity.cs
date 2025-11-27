using Tbp.DataAccess.Bases;

namespace Tbp.DataAccess.Entities
{
    /// <summary>
    /// Represents a record representing the Old or New Testament.
    /// </summary>
    /// <seealso cref="EntityBase" />
    public sealed class TestamentEntity : EntityBase<TestamentEntity>
    {
        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><b>true</b> to release both managed and unmanaged resources;
        /// <b>false</b> to release only unmanaged resources.</param>
        protected override void Dispose(bool disposing)
        {
            Name = null;
            base.Dispose(disposing);
        }

        /// <summary>
        /// Gets or sets the name of the testament.
        /// </summary>
        /// <value>
        /// A string containing the name value.
        /// </value>
        public string? Name { get; set; }

        /// <summary>
        /// Copies the data values from the specified source instance.
        /// </summary>
        /// <param name="source">
        /// The source <see cref="TestamentEntity" /> instance to read the values from.
        /// </param>
        public override void CopyFrom(TestamentEntity source)
        {
            Id = source.Id;
            Name = source.Name;
        }
    }
}
