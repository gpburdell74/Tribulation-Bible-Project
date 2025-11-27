using Adaptive.Intelligence.Shared.UI;
using Tbp.Model;

namespace Tbp.UI.Win32
{
    public partial class EditBookDialog : AdaptiveDialogBase
    {
        private Book? _book;

        public EditBookDialog()
        {
            InitializeComponent();
        }
        public EditBookDialog(Book book)
        {
            InitializeComponent();
            _book = book;
        }
        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        protected override void InitializeDataContent()
        {
            if (_book != null)
            {
                DialogHeader.Instructions =
                    $"Enter or modify the information about: {_book.Name} below.";

                NameLabel.Text = $"Book of {_book.Name}";
                OriginalNameText.Text = _book.OriginalName;
                AbbrevText.Text = _book.Abbreviation;
                AuthorText.Text = _book.Author;
                ChapterCountLabel.Text = _book.ChapterCount.ToString();
                DescriptionText.Text = _book.Description;
            }
        }

        protected override void AssignEventHandlers()
        {
            base.AssignEventHandlers();
            SaveCancelBar.SaveClicked += HandleSaveClicked;
            SaveCancelBar.CancelClicked += HandleCancelClicked;
        }
        protected override void RemoveEventHandlers()
        {
            SaveCancelBar.SaveClicked -= HandleSaveClicked;
            SaveCancelBar.CancelClicked -= HandleCancelClicked;
            base.RemoveEventHandlers();
        }
        protected override void SetPreLoadState()
        {
            Cursor = Cursors.WaitCursor;
            NameLabel.Enabled = false;
            OriginalNameText.Enabled = false;
            AbbrevText.Enabled = false;
            AuthorText.Enabled = false;
            ChapterCountLabel.Enabled = false;
            DescriptionText.Enabled = false;
            SaveCancelBar.Enabled = false;
            Application.DoEvents();
            SuspendLayout();
        }
        protected override void SetPostLoadState()
        {
            Cursor = Cursors.Default;
            NameLabel.Enabled = true;
            OriginalNameText.Enabled = true;
            AbbrevText.Enabled = true;
            AuthorText.Enabled = true;
            ChapterCountLabel.Enabled = true;
            DescriptionText.Enabled = true;
            SaveCancelBar.Enabled = true;
            ResumeLayout();
        }

        private void HandleSaveClicked(object? sender, EventArgs e)
        {
            SetPreLoadState();
            SaveEdits();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void HandleCancelClicked(object? sender, EventArgs e)
        {
            SetPreLoadState();
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void SaveEdits()
        {
            _book.OriginalName = OriginalNameText.Text;
            _book.Abbreviation = AbbrevText.Text;
            _book.Author = AuthorText.Text;
            _book.Description = DescriptionText.Text;
        }
    }
}
