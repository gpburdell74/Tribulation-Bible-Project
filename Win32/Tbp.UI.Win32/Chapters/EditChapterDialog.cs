using Adaptive.Intelligence.Shared.UI;
using Tbp.Model;
using Tbp.UI.Controls.Verses;

namespace Tbp.UI.Win32.Chapters
{
    /// <summary>
    /// Provides a dialog for editing the verses in a specific chapter.
    /// </summary>
    /// <seealso cref="AdaptiveDialogBase" />
    public partial class EditChapterDialog : AdaptiveDialogBase
    {
        public event EventHandler? SaveRequested;

        #region Private Member Declarations
        /// <summary>
        /// The chapter reference.
        /// </summary>
        private Chapter? _chapter;

        /// <summary>
        /// The translation ID value.
        /// </summary>
        private int _translationId;

        private string? _bookName;

        private List<EditVerseControl> _verseControls = new List<EditVerseControl>();
        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="EditChapterDialog"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public EditChapterDialog()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EditChapterDialog"/> class.
        /// </summary>
        /// <param name="chapter">The chapter.</param>
        public EditChapterDialog(Chapter chapter, int translationId, string bookName)
        {
            InitializeComponent();
            _chapter = chapter;
            _translationId = translationId;
            _bookName = bookName;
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

            components = null;
            _chapter = null;
            base.Dispose(disposing);
        }
        #endregion

        #region Protected Method Overrides
        protected override void AssignEventHandlers()
        {
            base.AssignEventHandlers();
        }
        protected override void RemoveEventHandlers()
        {
            base.RemoveEventHandlers();
        }
        protected override void SetDisplayState()
        {
            base.SetDisplayState();
        }
        protected override void SetPreLoadState()
        {
            base.SetPreLoadState();
        }
        protected override void SetPostLoadState()
        {
            base.SetPostLoadState();
        }
        protected override void InitializeDataContent()
        {
            ChapterLabel.Text = "Chapter " + _chapter.Number;
            CreateVerseList();
            CreateVerseControls();
        }
        #endregion

        #region
        #endregion


        #region
        #endregion

        #region
        #endregion

        #region Private Methods / Functions
        /// <summary>
        /// Creates the list of verses to select from.
        /// </summary>
        private void CreateVerseList()
        {
            if (_chapter != null && _chapter.Verses != null)
            {
                _chapter.LoadVerses(_translationId);
                foreach (Verse verse in _chapter.Verses)
                {
                    VerseList.Items.Add(verse.Number);
                }
            }
            if (VerseList.Items.Count > 0)
            {
                VerseList.SelectedIndex = 0;
            }
        }
        private void CreateVerseControls()
        {
            EditPanel.Visible = false;
            SuspendLayout();
            if (_chapter != null && _chapter.Verses != null)
            {
                foreach (Verse verse in _chapter.Verses)
                {
                    EditVerseControl ctl = new EditVerseControl(verse, _bookName, _chapter.Number);
                    EditPanel.Controls.Add(ctl);
                    ctl.Visible = true;
                    ctl.Dock = DockStyle.Top;
                    ctl.Height = 40;
                    ctl.NextVerseRequested += HandleNextVerseRequested;
                    ctl.SaveRequest += HandleSaveRequest;
                    ctl.BringToFront();
                    _verseControls.Add(ctl);
                }
            }
            if (VerseList.Items.Count > 0)
            {
                VerseList.SelectedIndex = 0;
            }
            ResumeLayout();
            EditPanel.Visible = true;
        }
        #endregion

        private void HandleNextVerseRequested(object? sender, EventArgs e)
        {
            EditVerseControl? ctl = sender as EditVerseControl;

            if (ctl != null)
            {
                int index = _verseControls.IndexOf(ctl);
                index++;
                if (index >= _verseControls.Count)
                    index = 0;
                ctl = _verseControls[index];
                ctl.Focus();
                ctl.SetToEditMoode();
            }
        }
        private void HandleSaveRequest(object? sender, EventArgs e)
        {
            SaveRequested?.Invoke(this, e);
        }
    }
}
