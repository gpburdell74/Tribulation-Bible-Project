namespace Tbp.DataAccess.Services
{
    /// <summary>
    /// Contains parsed information used for importing CSV content.
    /// </summary>
    internal class ImportMappingData
    {
        public string BookName { get; set; } = string.Empty;
        public int ChapterNumber { get; set; }
        public int VerseNumber { get; set; }
    }
}
