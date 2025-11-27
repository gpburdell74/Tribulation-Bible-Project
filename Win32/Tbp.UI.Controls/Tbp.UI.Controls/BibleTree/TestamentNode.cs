using System.ComponentModel;
using Tbp.DataAccess.Enumerations;
using Tbp.Model;

namespace Tbp.UI.Controls.BibleTree
{
    /// <summary>
    /// Encapsulates and represents the a node containing the content of a Testament of the Bible.
    /// </summary>
    /// <seealso cref="TreeNode" />
    public sealed class TestamentNode : TreeNode
    {
        #region Private Member Declarations
        /// <summary>
        /// The Old Testament.
        /// </summary>
        private const string NodeNameOld = "Old Testament";
        /// <summary>
        /// The New Testament.
        /// </summary>
        private const string NodeNameNew = "New Testament";
        /// <summary>
        /// The testament type.
        /// </summary>
        private Testaments _testamentType;

        /// <summary>
        /// The testament object reference.
        /// </summary>
        private Testament? _testament;
        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="TestamentNode"/> class.
        /// </summary>
        /// <param name="testamentType">
        /// A <see cref="Testaments"/> enumerated value indicating the testament being represented.
        /// </param>
        public TestamentNode(Testament testament)
        {
            _testament = testament;
            if (_testament.Name.Contains("Old"))
                _testamentType = Testaments.OldTestament;
            else
                _testamentType = Testaments.NewTestament;

            Text = testament.Name;
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets the reference to the testament object being represented.
        /// </summary>
        /// <value>
        /// The <see cref="Testament"/> instance, or <b>null</b>.
        /// </value>
        [Browsable(false),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Testament? Testament => _testament;
        /// <summary>
        /// Gets the type of the testament.
        /// </summary>
        /// <value>
        /// A <see cref="Testaments"/> enumerated value indicating the testament being represented.
        /// </value>
        [Browsable(false),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Testaments TestamentType => _testamentType;
        #endregion

        #region Public Methods / Functions
        /// <summary>
        /// Adds the book to the list.
        /// </summary>
        /// <param name="book">
        /// The reference to the <see cref="Book"/> instance.
        /// </param>
        public void AddBook(Book book)
        {
            BookNode newNode = new BookNode(book);
            Nodes.Add(newNode);
        }
        #endregion
    }
}