using Adaptive.Intelligence.Shared.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tbp.Model;

namespace Tbp.UI.Controls.Verses
{
    /// <summary>
    /// Provides a UI control for editing the text of a verse.
    /// </summary>
    /// <seealso cref="AdaptiveControlBase" />
    public partial class EditVerseControl : AdaptiveControlBase
    {
        public event EventHandler? SaveRequest;
        public event EventHandler? NextVerseRequested;

        #region Private Member Declarations
        /// <summary>
        /// The verse instance.
        /// </summary>
        private Verse? _verse;
        /// <summary>
        /// The display mode
        /// </summary>
        private bool _displayMode = true;

        private string? _bookName;
        private int _chapterNumber;

        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="EditVerseControl"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public EditVerseControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EditVerseControl"/> class.
        /// </summary>
        /// <param name="verse">The verse.</param>
        public EditVerseControl(Verse verse, string bookName, int chapterNumber)
        {
            InitializeComponent();
            _verse = verse;
            _bookName = bookName;
            _chapterNumber = chapterNumber;
        }
        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (!IsDisposed && disposing)
            {
                components.Dispose();
            }

            _bookName = null;
            _verse = null;
            components = null;
            base.Dispose(disposing);
        }
        #endregion

        #region Protected Method Overrides
        protected override void AssignEventHandlers()
        {
            base.AssignEventHandlers();
            DisplayModeLabel.MouseUp += HandleDisplayLabelClick;

            ViewMenuEdit.Click += HandleViewMenuEditClicked;
            SaveChangesButton.Click += HandleSaveChangesClicked;
            RevertButton.Click += HandleRevertClicked;
            CloseEditButton.Click += HandleCloseClicked;

            VerseEditText.KeyPress += HandleVerseKeyPress;
        }
        protected override void RemoveEventHandlers()
        {
            base.RemoveEventHandlers();
        }
        protected override void InitializeDataContent()
        {
            VerseNumberLabel.Text = _verse.Number.ToString();
            DisplayModeLabel.Text = _verse.Text;

            if (_verse != null)
            {
                DisplayModeLabel.Text = _verse.Text;
                VerseDescLabel.Text = _bookName + " " + _chapterNumber.ToString() + ":" + _verse.Number.ToString();
                VerseEditText.Text = _verse.Text;
            }
        }
        protected override void SetPreLoadState()
        {
            base.SetPreLoadState();
        }
        protected override void SetDisplayState()
        {
            if (_displayMode)
            {
                DisplayModeLabel.Visible = true;
                EditPanel.Visible = false;
                Height = 60;
            }
            else
            {
                DisplayModeLabel.Visible = false;
                EditPanel.Visible = true;
                Height = 120;
            }
        }
        #endregion

        #region Private EVent Handlers
        private void HandleDisplayLabelClick(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                ViewMenu.Show((Control)sender, new Point(e.X, e.Y));
            }
        }
        private void HandleViewMenuEditClicked(object? sender, EventArgs e)
        {
            _displayMode = false;
            SetState();
        }
        private void HandleSaveChangesClicked(object? sender, EventArgs e)
        {
            _verse.Text = VerseEditText.Text;
            DisplayModeLabel.Text = _verse.Text;
            _displayMode = true;
            SaveRequest?.Invoke(this, e);
            SetState();
        }
            private void HandleRevertClicked(object? sender, EventArgs e)
        {
            VerseEditText.Text = _verse.Text;
            DisplayModeLabel.Text = _verse.Text;
        }
            private void HandleCloseClicked(object? sender, EventArgs e)
        {
            _displayMode = true;
            SetState();
        }
        private void HandleVerseKeyPress(object? sender, KeyPressEventArgs e)
        {
            if (e.KeyChar =='\n')
            {
                e.Handled = true;
                _verse.Text = VerseEditText.Text;
                DisplayModeLabel.Text = _verse.Text;
                _displayMode = true;
                SaveRequest?.Invoke(this, e);
                SetState();
                NextVerseRequested?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                e.Handled = false;
            }
        }
        #endregion

        #region Public Methods / Functions
        public void SetToEditMoode()
        {
            _displayMode = false;
            SetState();
            VerseEditText.Focus();
        }
        #endregion

        #region
        #endregion

    }
}
