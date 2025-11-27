using Tbp.DataAccess.IO;

namespace Tbp.DataAccess.Entities.Tables
{
    /// <summary>
    /// Represents and manages a table of <see cref="VerseTextEntity"/> records.
    /// </summary>
    /// <seealso cref="TableBase{T}" />
    public sealed class VerseTextTable : TableBase<VerseTextEntity, VerseTextEntityReaderWriter>
    {
        /// <summary>
        /// Creates the reader/writer instance used to read data or write data.
        /// </summary>
        /// <returns>
        /// An instance of <see cref="VerseTextEntityReaderWriter"/> used to read from or
        /// write to a data source.
        /// </returns>
        protected override VerseTextEntityReaderWriter CreateReaderWriter()
        {
            return new VerseTextEntityReaderWriter();
        }

        /// <summary>
        /// Gets entity for the specified translation and verse.
        /// </summary>
        /// <param name="translationid">
        /// An integer containing the ID of the translation to query for.
        /// </param>
        /// <param name="verseId">
        /// An integer containing the ID of the verse to query for.
        /// </param>
        /// <returns>
        /// The matching <see cref="VerseTextEntity"/> instance if found; otherwise,
        /// returns <b>null</b>.
        /// </returns>
        public VerseTextEntity? GetForTranslationAndVerse(int translationid, int verseId)
        {
            VerseTextEntity? text = null;
            if (TableData != null)
            {
                VerseTextEntity? entity = TableData.FirstOrDefault(x => x.TranslationId == translationid && x.VerseId == verseId);
                if (entity != null)
                    text = entity;
            }
            return text;

        }
    }
}
