using Adaptive.Intelligence.Shared.UI;
using System.ComponentModel;
using Tbp.Model;

namespace Tbp.UI.Controls.BibleTree
{
    /// <summary>
    /// Provides a UI element to display the books and chapters of the Bible in a hierarchical tree structure.
    /// </summary>
    /// <seealso cref="TreeView" />
    public partial class BibleTreeViewControl : AdaptiveTreeView
    {
        #region Public Events
        /// <summary>
        /// Occurs when a book is selected.
        /// </summary>
        public event EventHandler? BookSelected;
        /// <summary>
        /// Occurs when a chapter is selected.
        /// </summary>
        public event EventHandler? ChapterSelected;
        /// <summary>
        /// Occurs when the root node is selected.
        /// </summary>
        public event EventHandler? RootSelected;
        /// <summary>
        /// Occurs when a Testament node is selected.
        /// </summary>
        public event EventHandler? TestamentSelected;
        #endregion

        #region Private Member Declarations
        /// <summary>
        /// The Old and New testaments list.
        /// </summary>
        private TestamentCollection? _testaments;

        /// <summary>
        /// The list of books to be displayed.
        /// </summary>
        private BookCollection? _otBooks;

        /// <summary>
        /// The list of books to be displayed.
        /// </summary>
        private BookCollection? _ntBooks;

        /// <summary>
        /// The root node.
        /// </summary>
        private BibleTreeRootNode? _rootNode;

        /// <summary>
        /// The selected chapter instance.
        /// </summary>
        private Chapter? _selectedChapter;


        /// <summary>
        /// The selected book instance.
        /// </summary>
        private Book? _selectedBook;

        /// <summary>
        /// The selected testament instance.
        /// </summary>
        private Testament? _selectedTestament;
        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="BibleTreeViewControl"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public BibleTreeViewControl()
        {
        }

        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
        protected override void Dispose(bool disposing)
        {
            _testaments = null;
            _otBooks = null;
            _ntBooks = null;
            _selectedBook = null;
            _selectedChapter = null;
            _selectedTestament = null;

            base.Dispose(disposing);
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets the reference to the currenty selected chapter in the tree view.
        /// </summary>
        /// <value>
        /// The selected <see cref="Chapter"/> instance, or <b>null</b> if one is not selected.
        /// </value>
        [Browsable(false),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Chapter? SelectedChapter => _selectedChapter;

        /// <summary>
        /// Gets the reference to the currenty selected book in the tree view.
        /// </summary>
        /// <value>
        /// The selected <see cref="Chapter"/> instance, or <b>null</b> if one is not selected.
        /// </value>
        [Browsable(false),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Book? SelectedBook => _selectedBook;

        /// <summary>
        /// Gets the reference to the currenty selected testament in the tree view.
        /// </summary>
        /// <value>
        /// The selected <see cref="Chapter"/> instance, or <b>null</b> if one is not selected.
        /// </value>
        [Browsable(false),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Testament? SelectedTestament => _selectedTestament;

        /// <summary>
        /// Gets or sets the reference to the list of testaments.
        /// </summary>
        /// <value>
        /// A <see cref="TestamentCollection"/> instance.
        /// </value>
        [Browsable(false),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TestamentCollection? Testaments
        {
            get => _testaments;
            set
            {
                Nodes.Clear();
                _testaments = value;
                SetContent();
                Invalidate();
            }
        }

        #endregion

        #region Event Methods
        /// <summary>
        /// Raises the <see cref="BookSelected" /> event.
        /// </summary>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void OnBookSelected(EventArgs e)
        {
            ContinueInMainThread(() =>
            {
                BookSelected?.Invoke(this, e);
            });
        }

        /// <summary>
        /// Raises the <see cref="ChapterSelected" /> event.
        /// </summary>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void OnChapterSelected(EventArgs e)
        {
            ContinueInMainThread(() =>
            {
                ChapterSelected?.Invoke(this, e);
            });
        }

        /// <summary>
        /// Raises the <see cref="RootSelected" /> event.
        /// </summary>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void OnRootSelected(EventArgs e)
        {
            ContinueInMainThread(() =>
            {
                RootSelected?.Invoke(this, e);
            });
        }

        /// <summary>
        /// Raises the <see cref="TestamentSelected" /> event.
        /// </summary>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void OnTestamentSelected(EventArgs e)
        {
            ContinueInMainThread(() =>
            {
                TestamentSelected?.Invoke(this, e);
            });
        }
        #endregion

        #region Protected Method Overrides
        /// <summary>
        /// Raises the <see cref="NodeMouseClick" /> event.
        /// </summary>
        /// <param name="e">
        /// A <see cref="TreeNodeMouseClickEventArgs" /> that contains the event data.
        /// </param>
        protected override void OnNodeMouseClick(TreeNodeMouseClickEventArgs e)
        {
            base.OnNodeMouseClick(e);
            ProcessBasedOnNodeType(e.Node);
        }
        #endregion

        #region Public Methods / Functions
        /// <summary>
        /// Loads the content and sets the UI state of the control.
        /// </summary>
        public void SetContent()
        {
            _otBooks?.Clear();
            _ntBooks?.Clear();

            if (_testaments != null && _testaments.Count > 0)
            {
                _otBooks = new BookCollection();
                _ntBooks = new BookCollection();

                _otBooks.LoadForTestament(_testaments[0].Id);
                _ntBooks.LoadForTestament(_testaments[1].Id);

                CreateRoot();
                CreateOldTestamentTree();
                CreateNewTestamentTree();
            }
        }
        #endregion

        #region Private Methods / Functions
        /// <summary>
        /// Creates the root node for the tree.
        /// </summary>
        private void CreateRoot()
        {
            _rootNode = new BibleTreeRootNode(_testaments!);
            Nodes.Add(_rootNode);
        }

        /// <summary>
        /// Creates the nodes of the tree for the old testament objects.
        /// </summary>
        private void CreateOldTestamentTree()
        {
            if (_otBooks != null && _rootNode != null)
            {
                int length = _otBooks.Count;
                for (int index = 0; index < length; index++)
                {
                    _rootNode.OldTestamentNode.AddBook(_otBooks[index]);
                }
            }

        }
        
        /// <summary>
        /// Creates the nodes of the tree for the new testament objects.
        /// </summary>
        private void CreateNewTestamentTree()
        {
            if (_rootNode != null && _ntBooks != null)
            {
                int length = _ntBooks.Count;
                for (int index = 0; index < length; index++)
                {
                    _rootNode.NewTestamentNode.AddBook(_ntBooks[index]);
                }
            }
        }

        /// <summary>
        /// Sets the user selections based on the type of node that the user selected.
        /// </summary>
        /// <param name="selectedNode">
        /// The reference to the selected <see cref="TreeNode"/>.
        /// </param>
        private void ProcessBasedOnNodeType(TreeNode? selectedNode)
        {
            if (selectedNode == null)
            {
                _selectedChapter = null;
                _selectedBook = null;
                _selectedTestament = null;
                SelectedNode = _rootNode;
                OnRootSelected(EventArgs.Empty);
            }
            else
            {
                switch (selectedNode)
                {
                    case BibleTreeRootNode rootNode:
                        _selectedChapter = null;
                        _selectedBook = null;
                        _selectedTestament = null;
                        OnRootSelected(EventArgs.Empty);
                        OnTestamentSelected(EventArgs.Empty);
                        OnBookSelected(EventArgs.Empty);
                        OnChapterSelected(EventArgs.Empty);
                        break;

                    case TestamentNode testamentNode:
                        _selectedChapter = null;
                        _selectedBook = null;
                        _selectedTestament = testamentNode.Testament;
                        OnTestamentSelected(EventArgs.Empty);
                        OnTestamentSelected(EventArgs.Empty);
                        OnBookSelected(EventArgs.Empty);
                        OnChapterSelected(EventArgs.Empty);
                        break;

                    case BookNode bookNode:
                        _selectedChapter = null;
                        _selectedBook = bookNode.Book;
                        _selectedTestament = bookNode.GetTestament();
                        OnTestamentSelected(EventArgs.Empty);
                        OnBookSelected(EventArgs.Empty);
                        OnChapterSelected(EventArgs.Empty);
                        break;

                    case ChapterNode chapterNode:
                        _selectedChapter = chapterNode.Chapter;
                        _selectedBook = chapterNode.GetBook();
                        _selectedTestament = chapterNode.GetTestament();
                        OnTestamentSelected(EventArgs.Empty);
                        OnBookSelected(EventArgs.Empty);
                        OnChapterSelected(EventArgs.Empty);
                        break;
                }
            }
        }
        #endregion
    }
}
