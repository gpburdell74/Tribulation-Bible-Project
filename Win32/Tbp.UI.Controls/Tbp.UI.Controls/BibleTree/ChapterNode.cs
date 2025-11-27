using System.ComponentModel;
using Tbp.Model;

namespace Tbp.UI.Controls.BibleTree
{
    /// <summary>
    /// Encapsulates and represents the a node containing the content of a Chapter of the Bible.
    /// </summary>
    /// <seealso cref="TreeNode" />
    public sealed class ChapterNode : TreeNode
    {
        #region Private Member Declarations
        /// <summary>
        /// The reference to the Chapter instance.
        /// </summary>
        private Chapter? _chapter;
        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="ChapterNode"/> class.
        /// </summary>
        /// <param name="Chapter">
        /// The reference to the <see cref="Chapter"/> instance being represented.
        /// </param>
        public ChapterNode(Chapter Chapter) : base()
        {
            _chapter = Chapter;
            Text = Number.ToString();
        }

        /// <summary>
        /// Finalizes an instance of the <see cref="ChapterNode"/> class.
        /// </summary>
        ~ChapterNode()
        {
            _chapter = null;
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets the reference to the chapter instance.
        /// </summary>
        /// <value>
        /// The <see cref="Chapter"/> instance being represented.
        /// </value>
        [Browsable(false),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Chapter? Chapter => _chapter;

        /// <summary>
        /// Gets the number of the chapter.
        /// </summary>
        /// <value>
        /// An integer specifying the chapter number, or zero(0) if no associated object.
        /// </value>
        [Browsable(false),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Number
        {
            get
            {
                if (_chapter == null)
                    return 0;
                else
                    return _chapter.Number;
            }
        }
        #endregion

        #region Public Methods / Functions
        /// <summary>
        /// Gets the parent book object containing the chapter.
        /// </summary>
        /// <returns>
        /// The <see cref="Book"/> containing the current <see cref="Chapter"/> being represented.
        /// </returns>
        public Book? GetBook()
        {
            Book? book = null;

            if (_chapter != null)
            {
                if (Parent is BookNode bookNode)
                    book = bookNode.Book;
            }
            return book;
        }
        /// <summary>
        /// Gets the parent testament from the parent book object containing the chapter.
        /// </summary>
        /// <returns>
        /// The <see cref="Testament"/> containing the current <see cref="Book"/> of the <see cref="Chapter"/> being represented.
        /// </returns>
        public Testament? GetTestament()
        {
            Testament? testament = null;

            if (_chapter != null)
            {
                if (Parent is BookNode bookNode)
                {
                    testament = bookNode.GetTestament();
                }
            }
            return testament;
        }
        #endregion
    }
}