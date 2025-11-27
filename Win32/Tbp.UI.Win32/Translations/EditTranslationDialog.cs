using Adaptive.Intelligence.Shared.UI;
using System.Runtime.Versioning;
using Tbp.Model;

namespace Tbp.UI.Win32.Translations
{
    /// <summary>
    /// Provides a dialog for editing a translation.
    /// </summary>
    /// <seealso cref="AdaptiveDialogBase" />
    [SupportedOSPlatform("windows")]
    public partial class EditTranslationDialog : AdaptiveDialogBase
    {
        #region Private Member Declarations
        /// <summary>
        /// The translation to edit.
        /// </summary>
        private Translation? _translation;
        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="AddTranslationDialog"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public EditTranslationDialog()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AddTranslationDialog"/> class.
        /// </summary>
        /// <param name="translation">
        /// The <see cref="Translation"/> instance to edit.
        /// </param>
        public EditTranslationDialog(Translation translation)
        {
            InitializeComponent();
            _translation = translation;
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

            _translation = null;
            components = null;
            base.Dispose(disposing);
        }
        #endregion

        #region Protected Method Overrides
        /// <summary>
        /// Assigns the event handlers for the controls on the dialog.
        /// </summary>
        protected override void AssignEventHandlers()
        {
            base.AssignEventHandlers();
            SaveCancelBar.SaveClicked += HandleSaveClicked;
            SaveCancelBar.CancelClicked += HandleCancelClicked;
        }

        /// <summary>
        /// Removes the event handlers for the controls on the dialog.
        /// </summary>
        protected override void RemoveEventHandlers()
        {
            SaveCancelBar.SaveClicked -= HandleSaveClicked;
            SaveCancelBar.CancelClicked -= HandleCancelClicked;
            base.RemoveEventHandlers();
        }

        /// <summary>
        /// Sets the display state for the controls on the dialog based on
        /// current conditions.
        /// </summary>
        /// <remarks>
        /// This is called by <see cref="AdaptiveDialogBase.SetState" /> after <see cref="AdaptiveDialogBase.SetSecurityState" /> is called.
        /// </remarks>
        protected override void SetDisplayState()
        {
            bool canSave = NameText.Text.Length > 0 && _translation != null;

            SaveCancelBar.SaveButtonEnabled = canSave;
        }

        /// <summary>
        /// Sets the state of the UI controls before the data content is loaded.
        /// </summary>
        protected override void SetPreLoadState()
        {
            Cursor = Cursors.WaitCursor;
            NameText.Enabled = false;
            DescriptionText.Enabled = false;
            AbbreviationText.Enabled = false;
            AuthorText.Enabled = false;
            SourceText.Enabled = false;
            SaveCancelBar.Enabled = false;
            Application.DoEvents();
            SuspendLayout();
        }

        /// <summary>
        /// Sets the state of the UI controls after the data content is loaded.
        /// </summary>
        protected override void SetPostLoadState()
        {
            Cursor = Cursors.Default;
            NameText.Enabled = true;
            DescriptionText.Enabled = true;
            AbbreviationText.Enabled = true;
            AuthorText.Enabled = true;
            SourceText.Enabled = true;
            SaveCancelBar.Enabled = true;
            ResumeLayout();
        }

        /// <summary>
        /// Initializes the control and dialog state according to the form data.
        /// </summary>
        protected override void InitializeDataContent()
        {
            if (_translation != null)
            {
                NameText.Text = _translation.Name;
                AbbreviationText.Text = _translation.Abbreviation;
                DescriptionText.Text = _translation.Description;
                AuthorText.Text = _translation.PrimaryAuthor;
                SourceText.Text = _translation.Source;
            }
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
            SaveTranslation();
            DialogResult = DialogResult.OK;
            Close();
        }
        #endregion

        #region Private Methods / Functions
        /// <summary>
        /// Saves the user edits to the translation instance.
        /// </summary>
        private void SaveTranslation()
        {
            if (_translation != null)
            {
                _translation.Name = NameText.Text;
                _translation.Abbreviation = AbbreviationText.Text;
                _translation.Description = DescriptionText.Text;
                _translation.PrimaryAuthor = AuthorText.Text;
                _translation.Source = SourceText.Text;
            }
        }
        #endregion
    }
}
