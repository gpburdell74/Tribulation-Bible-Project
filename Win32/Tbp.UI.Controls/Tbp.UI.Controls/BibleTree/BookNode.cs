using Tbp.Model;

namespace Tbp.UI.Controls.BibleTree
{
    /// <summary>
    /// Encapsulates and represents the a node containing the content of a book of the Bible.
    /// </summary>
    /// <seealso cref="TreeNode" />
    public sealed class BookNode : TreeNode
    {
        #region Private Member Declarations
        /// <summary>
        /// The reference to the book instance.
        /// </summary>
        private Book? _book;
        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="BookNode"/> class.
        /// </summary>
        /// <param name="book">
        /// The reference to the <see cref="Book"/> instance being represented.
        /// </param>
        public BookNode(Book book) : base()
        {
            _book = book;
            Text = _book.Name;
            AddChapters();
        }
        /// <summary>
        /// Finalizes an instance of the <see cref="BookNode"/> class.
        /// </summary>
        ~BookNode()
        {
            Nodes.Clear();
            _book = null;
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets the reference to the book.
        /// </summary>
        /// <value>
        /// The reference to the <see cref="Book"/> instance being represented.
        /// </value>
        public Book? Book => _book;
        #endregion

        #region Public Methods / Functions
        /// <summary>
        /// Gets the testament for the Book being represented.
        /// </summary>
        /// <returns>
        /// A <see cref="Testament"/> instance, or <b>null</b>.
        /// </returns>
        public Testament? GetTestament()
        {
            Testament? testament = null;
            if (Parent is TestamentNode testamentNode)
            {
                testament = testamentNode.Testament;
            }
            return testament;
        }
        #endregion

        #region Private Methods / Functions
        /// <summary>
        /// Adds the book to the list.
        /// </summary>
        /// <param name="book">
        /// The reference to the <see cref="Book"/> instance.
        /// </param>
        private void AddChapters()
        {
            if (_book != null)
            {
                Nodes.Clear();
                int length = _book.ChapterCount;
                List<ChapterNode> chapterList = new List<ChapterNode>(length);

                for (int count = 0; count < length; count++)
                {
                    Chapter? chapter = _book.GetChapter(count + 1);
                    if (chapter != null)
                    {
                        ChapterNode newNode = new ChapterNode(chapter);
                        chapterList.Add(newNode);
                    }
                }

                Nodes.AddRange(chapterList.ToArray());
                chapterList.Clear();
            }
        }
        #endregion
    }
}
