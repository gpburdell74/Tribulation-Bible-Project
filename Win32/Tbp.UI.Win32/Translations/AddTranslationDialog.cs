using Adaptive.Intelligence.Shared.UI;
using System.Runtime.Versioning;
using Tbp.Model;

namespace Tbp.UI.Win32.Translations
{
    /// <summary>
    /// Provides a dialog for creating a new translataion.
    /// </summary>
    /// <seealso cref="AdaptiveDialogBase" />
    [SupportedOSPlatform("windows")]
    public partial class AddTranslationDialog : AdaptiveDialogBase
    {
        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="AddTranslationDialog"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public AddTranslationDialog()
        {
            InitializeComponent();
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
            bool canSave = NameText.Text.Length > 0;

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
        #endregion

        #region Public Methods / Functions
        /// <summary>
        /// Creates the translation instance from the user-entered data.
        /// </summary>
        /// <returns>
        /// The new <see cref="Translation"/> instance.
        /// </returns>
        public Translation CreateTranslation()
        {
            return new Translation
            {
                Name = NameText.Text,
                Abbreviation = AbbreviationText.Text,
                Description = DescriptionText.Text,
                PrimaryAuthor = AuthorText.Text,
                Source = SourceText.Text
            };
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
