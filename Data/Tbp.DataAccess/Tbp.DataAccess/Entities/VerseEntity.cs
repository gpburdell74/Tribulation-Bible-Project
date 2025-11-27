using Tbp.DataAccess.Bases;

namespace Tbp.DataAccess.Entities
{
    /// <summary>
    /// Represents a record defining a verse in a chapter in a book.
    /// </summary>
    /// <seealso cref="EntityBase" />
    public sealed class VerseEntity : EntityBase<VerseEntity>
    {
        /// <summary>
        /// Gets or sets the ID of the containing chapter record.
        /// </summary>
        /// <value>
        /// An integer representing the chapter ID.
        /// </value>
        public int ChapterId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the verse is a "red letter" verse.
        /// </summary>
        /// <value>
        ///   <c>true</c> if the verse is printed in red letters; otherwise, <c>false</c>.
        /// </value>
        public bool RedLetter { get; set; }

        /// <summary>
        /// Gets or sets the number of the verse.
        /// </summary>
        /// <value>
        /// An integer containing the verse number.
        /// </value>
        public int Number { get; set; }

        /// <summary>
        /// Copies the data values from the specified source instance.
        /// </summary>
        /// <param name="source">
        /// The source <see cref="VerseEntity" /> instance to read the values from.
        /// </param>
        public override void CopyFrom(VerseEntity source)
        {
            Id = source.Id;
            ChapterId = source.ChapterId;
            RedLetter = source.RedLetter;
            Number = source.Number;
        }
    }
}
