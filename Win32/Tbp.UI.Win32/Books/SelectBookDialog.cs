using Adaptive.Intelligence.Shared.UI;
using System.ComponentModel;
using Tbp.Model;

namespace Tbp.UI.Win32
{
    /// <summary>
    /// Provides a dialog for selecting a book.
    /// </summary>
    /// <seealso cref="AdaptiveDialogBase" />
    public partial class SelectBookDialog : AdaptiveDialogBase
    {
        #region Private Member Declarations
        /// <summary>
        /// The OT books list reference.
        /// </summary>
        private BookCollection? _oldTesamentBooks;
        /// <summary>
        /// The NT books list reference.
        /// </summary>
        private BookCollection? _newTesamentBooks;

        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="SelectBookDialog"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public SelectBookDialog()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SelectBookDialog"/> class.
        /// </summary>
        /// <param name="books">
        /// The reference to the list of books to use.
        /// </param>
        public SelectBookDialog(BookCollection oldTestamentBooks, BookCollection newTestamentBooks)
        {
            InitializeComponent();
            _oldTesamentBooks = oldTestamentBooks;
            _newTesamentBooks = newTestamentBooks;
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

            _oldTesamentBooks = null;
            _newTesamentBooks = null;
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
        public Book? SelectedBook
        {
            get
            {
                if (BookList.SelectedItems.Count == 0)
                {
                    return null;
                }
                else
                {
                    return (Book?)BookList.SelectedItems[0].Tag;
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
            BookList.SelectedIndexChanged += HandleGenericControlChange;
            SaveCancelBar.SaveClicked += HandleSaveClicked;
            SaveCancelBar.CancelClicked += HandleCancelClicked;
        }

        /// <summary>
        /// Removes the event handlers for the controls on the dialog.
        /// </summary>
        protected override void RemoveEventHandlers()
        {
            BookList.SelectedIndexChanged += HandleGenericControlChange;
            SaveCancelBar.SaveClicked += HandleSaveClicked;
            SaveCancelBar.CancelClicked += HandleCancelClicked;
            base.RemoveEventHandlers();
        }

        /// <summary>
        /// Initializes the control and dialog state according to the form data.
        /// </summary>
        protected override void InitializeDataContent()
        {
            if (_oldTesamentBooks != null)
            {
                foreach (Book book in _oldTesamentBooks)
                {
                    ListViewItem item = new ListViewItem(book.Name);
                    item.BackColor = Color.LightGray;
                    item.SubItems.Add(book.Author);
                    item.SubItems.Add(book.Description);
                    item.SubItems.Add("Old Testament");
                    item.SubItems.Add(book.OrdinalIndex.ToString());
                    item.Tag = book;
                    BookList.Items.Add(item);
                }
            }
            if (_newTesamentBooks != null)
            {
                foreach (Book book in _newTesamentBooks)
                {
                    ListViewItem item = new ListViewItem(book.Name);
                    item.BackColor = Color.LightBlue;
                    item.SubItems.Add(book.Author);
                    item.SubItems.Add(book.Description);
                    item.SubItems.Add("New Testament");
                    item.SubItems.Add(book.OrdinalIndex.ToString());
                    item.Tag = book;
                    BookList.Items.Add(item);
                }
            }
            if (BookList.Items.Count > 0)
                BookList.Items[0].Selected = true;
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
            SaveCancelBar.SaveButtonEnabled = BookList.SelectedItems.Count > 0;
        }

        /// <summary>
        /// Sets the state of the UI controls before the data content is loaded.
        /// </summary>
        protected override void SetPreLoadState()
        {
            Cursor = Cursors.WaitCursor;
            BookList.Enabled = false;
            SaveCancelBar.Enabled = false;
            SuspendLayout();
        }

        /// <summary>
        /// Sets the state of the UI controls after the data content is loaded.
        /// </summary>
        protected override void SetPostLoadState()
        {
            Cursor = Cursors.Default;
            BookList.Enabled = true;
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
