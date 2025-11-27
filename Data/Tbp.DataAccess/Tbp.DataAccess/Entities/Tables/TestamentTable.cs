using Tbp.DataAccess.IO;

namespace Tbp.DataAccess.Entities.Tables
{
    /// <summary>
    /// Represents and manages a table of <see cref="TestamentEntity"/> records.
    /// </summary>
    /// <seealso cref="TableBase{T}" />
    public sealed class TestamentTable : TableBase<TestamentEntity, TestamentEntityReaderWriter>
    {
        /// <summary>
        /// Gets the record ID value for the Old Testament record entry.
        /// </summary>
        /// <value>
        /// An integer containing the record Id.
        /// </value>
        public int OldTestamentId
        {
            get
            {
                int id = -1;

                TestamentEntity? record = Record(0);
                if (record != null)
                    id = record.Id;
                return id;
            }
        }

        /// <summary>
        /// Gets the record ID value for the New Testament record entry.
        /// </summary>
        /// <value>
        /// An integer containing the record Id.
        /// </value>
        public int NewTestamentId
        {
            get
            {
                int id = -1;

                TestamentEntity? record = Record(1);
                if (record != null)
                    id = record.Id;
                return id;
            }
        }

        /// <summary>
        /// Creates the reader/writer instance used to read data or write data.
        /// </summary>
        /// <returns>
        /// An instance of <see cref="TestamentEntityReaderWriter"/> used to read from or
        /// write to a data source.
        /// </returns>
        protected override TestamentEntityReaderWriter CreateReaderWriter()
        {
            return new TestamentEntityReaderWriter();
        }
    }
}
