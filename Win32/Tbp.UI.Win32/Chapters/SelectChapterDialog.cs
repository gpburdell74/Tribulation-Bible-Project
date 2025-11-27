using Adaptive.Intelligence.Shared.UI;
using System.ComponentModel;
using Tbp.Model;

namespace Tbp.UI.Win32.Chapters
{
    /// <summary>
    /// Provides a dialog for the user to select a specific chapter.
    /// </summary>
    /// <seealso cref="AdaptiveDialogBase" />
    public partial class SelectChapterDialog : AdaptiveDialogBase
    {
        #region Private Member Declarations
        /// <summary>
        /// The chatper list reference.
        /// </summary>
        private ChapterCollection? _chapters;
        /// <summary>
        /// The book containing the chapters.
        /// </summary>
        private Book? _book;

        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="SelectChapterDialog"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public SelectChapterDialog()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SelectChapterDialog"/> class.
        /// </summary>
        /// <param name="book">
        /// The reference to the book containing the chapter list.
        /// </param>
        public SelectChapterDialog(Book book)
        {
            InitializeComponent();
            _book = book;
            _chapters = book.Chapters;
        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (!IsDisposed && disposing)
            {
                components?.Dispose();
            }

            _book = null;
            _chapters = null;
            components = null;
            base.Dispose(disposing);
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets the referece to the selected book.
        /// </summary>
        /// <value>
        /// The selected <see cref="Book"/> instance, or <b>null</b>.
        /// </value>
        [Browsable(false),
            DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Chapter? SelectedChapter
        {
            get
            {
                if (ChapterList.SelectedItems.Count == 0)
                {
                    return null;
                }
                else
                {
                    return (Chapter?)ChapterList.SelectedItems[0].Tag;
                }
            }
        }
        #endregion

        #region Protected Method Overrides        
        /// <summary>
        /// Assigns the event handlers for the controls on the dialog.
        /// </summary>
        protected override void AssignEventHandlers()
        {
            base.AssignEventHandlers();
            ChapterList.SelectedIndexChanged += HandleGenericControlChange;
            SaveCancelBar.SaveClicked += HandleSaveClicked;
            SaveCancelBar.CancelClicked += HandleCancelClicked;
        }

        /// <summary>
        /// Removes the event handlers for the controls on the dialog.
        /// </summary>
        protected override void RemoveEventHandlers()
        {
            ChapterList.SelectedIndexChanged += HandleGenericControlChange;
            SaveCancelBar.SaveClicked += HandleSaveClicked;
            SaveCancelBar.CancelClicked += HandleCancelClicked;
            base.RemoveEventHandlers();
        }

        /// <summary>
        /// Initializes the control and dialog state according to the form data.
        /// </summary>
        protected override void InitializeDataContent()
        {
            if (_book != null && _chapters != null)
            {
                string name = _book.Name;
                foreach (Chapter chapter in _chapters)
                {
                    ListViewItem item = new ListViewItem(name + " " + chapter.Number);
                    item.Tag = chapter;
                    ChapterList.Items.Add(item);
                }
            }

            if (ChapterList.Items.Count > 0)
                ChapterList.Items[0].Selected = true;
        }

        /// <summary>
        /// When implemented in a derived class, sets the display state for the controls on the dialog based on
        /// current conditions.
        /// </summary>
        /// <remarks>
        /// This is called by <see cref="AdaptiveDialogBase.SetState" /> after <see cref="AdaptiveDialogBase.SetSecurityState" /> is called.
        /// </remarks>
        protected override void SetDisplayState()
        {
            SaveCancelBar.SaveButtonEnabled = ChapterList.SelectedItems.Count > 0;
        }

        /// <summary>
        /// Sets the state of the UI controls before the data content is loaded.
        /// </summary>
        protected override void SetPreLoadState()
        {
            Cursor = Cursors.WaitCursor;
            ChapterList.Enabled = false;
            SaveCancelBar.Enabled = false;
            SuspendLayout();
        }

        /// <summary>
        /// Sets the state of the UI controls after the data content is loaded.
        /// </summary>
        protected override void SetPostLoadState()
        {
            Cursor = Cursors.Default;
            ChapterList.Enabled = true;
            SaveCancelBar.Enabled = true;
            ResumeLayout();
        }
        #endregion

        #region Private Event Handlers
        /// <summary>
        /// Handles the event when the Cancel button is clicked.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void HandleCancelClicked(object? sender, EventArgs e)
        {
            SetPreLoadState();
            DialogResult = DialogResult.Cancel;
            Close();
        }
        /// <summary>
        /// Handles the event when the Save button is clicked.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void HandleSaveClicked(object? sender, EventArgs e)
        {
            SetPreLoadState();
            DialogResult = DialogResult.OK;
            Close();
        }
        #endregion
    }
}
