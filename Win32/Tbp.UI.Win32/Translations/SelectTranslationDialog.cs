using Adaptive.Intelligence.Shared.UI;
using System.ComponentModel;
using Tbp.Model;

namespace Tbp.UI.Win32.Translations
{
    /// <summary>
    /// Provides a dialog for selecting a translation.
    /// </summary>
    /// <seealso cref="AdaptiveDialogBase" />
    public partial class SelectTranslationDialog : AdaptiveDialogBase
    {
        #region Private Member Declarations
        /// <summary>
        /// The translations list reference.
        /// </summary>
        private TranslationCollection? _translations;
        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="SelectTranslationDialog"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public SelectTranslationDialog()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SelectTranslationDialog"/> class.
        /// </summary>
        /// <param name="translations">
        /// The reference to the list of translations to use.
        /// </param>
        public SelectTranslationDialog(TranslationCollection translations)
        {
            InitializeComponent();
            _translations = translations;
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

            _translations = null;
            components = null;
            base.Dispose(disposing);
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets the referece to the selected translation.
        /// </summary>
        /// <value>
        /// The selected <see cref="Translation"/> instance, or <b>null</b>.
        /// </value>
        [Browsable(false),
            DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Translation? SelectedTranslation
        {
            get
            {
                if (_translations == null || TranslationList.SelectedItems.Count == 0)
                {
                    return null;
                }
                else
                {
                    return (Translation?)TranslationList.SelectedItems[0].Tag;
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
            TranslationList.SelectedIndexChanged += HandleGenericControlChange;
            SaveCancelBar.SaveClicked += HandleSaveClicked;
            SaveCancelBar.CancelClicked += HandleCancelClicked;
        }

        /// <summary>
        /// Removes the event handlers for the controls on the dialog.
        /// </summary>
        protected override void RemoveEventHandlers()
        {
            TranslationList.SelectedIndexChanged += HandleGenericControlChange;
            SaveCancelBar.SaveClicked += HandleSaveClicked;
            SaveCancelBar.CancelClicked += HandleCancelClicked;
            base.RemoveEventHandlers();
        }

        /// <summary>
        /// Initializes the control and dialog state according to the form data.
        /// </summary>
        protected override void InitializeDataContent()
        {
            if (_translations != null)
            {
                foreach (Translation translation in _translations)
                {
                    if (translation.Name != "Empty Template")
                    {
                        ListViewItem item = new ListViewItem(translation.Name);
                        item.SubItems.Add(translation.Abbreviation);
                        item.SubItems.Add(translation.Description);
                        item.Tag = translation;
                        TranslationList.Items.Add(item);
                    }
                }
            }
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
            SaveCancelBar.SaveButtonEnabled = TranslationList.SelectedItems.Count > 0;
        }

        /// <summary>
        /// Sets the state of the UI controls before the data content is loaded.
        /// </summary>
        protected override void SetPreLoadState()
        {
            Cursor = Cursors.WaitCursor;
            TranslationList.Enabled = false;
            SaveCancelBar.Enabled = false;
            SuspendLayout();
        }

        /// <summary>
        /// Sets the state of the UI controls after the data content is loaded.
        /// </summary>
        protected override void SetPostLoadState()
        {
            Cursor = Cursors.Default;
            TranslationList.Enabled = true;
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
