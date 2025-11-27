using Tbp.Model;

namespace Tbp.UI.Controls.BibleTree
{
    /// <summary>
    /// Encapsulates and represents the root node of the Bible Tree View.
    /// </summary>
    /// <seealso cref="TreeNode" />
    public sealed class BibleTreeRootNode : TreeNode
    {
        #region Public Events
        #endregion

        #region Private Member Declarations
        private const string NodeName = "Bible";

        private TestamentNode _oldTestamentNode;
        private TestamentNode _newTestamentNode;
        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="BibleTreeRootNode"/> class.
        /// </summary>
        /// <param name="testaments">
        /// A reference to the <see cref="TestamentCollection"/>.
        /// </param>
        public BibleTreeRootNode(TestamentCollection testaments)
            : base(NodeName)
        {
            // Add the Old and New Testament.
            _oldTestamentNode = new TestamentNode(testaments[0]);
            _newTestamentNode = new TestamentNode(testaments[1]);

            Nodes.Add(_oldTestamentNode);
            Nodes.Add(_newTestamentNode);
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets the refernece to the tree node containing the Old Testament objects.
        /// </summary>
        /// <value>
        /// The <see cref="TestamentNode"/> instance.
        /// </value>
        public TestamentNode OldTestamentNode => _oldTestamentNode;

        /// <summary>
        /// Gets the refernece to the tree node containing the New Testament objects.
        /// </summary>
        /// <value>
        /// The <see cref="TestamentNode"/> instance.
        /// </value>
        public TestamentNode NewTestamentNode => _newTestamentNode;
        #endregion

        #region Public Methods / Functions
        #endregion

        #region Private Event Handlers
        #endregion

        #region Private Methods / Functions
        #endregion
    }
}
