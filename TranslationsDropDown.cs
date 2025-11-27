using Adaptive.Intelligence.Shared.UI.Controls;
using System.ComponentModel;
using Tbp.Model;

namespace Tbp.UI.Controls
{
    /// <summary>
    /// Provides a control for selecting from a list of translations.
    /// </summary>
    /// <seealso cref="ComboBox" />
    public sealed class TranslationsDropDown : AdvancedComboBox
    {
        #region Public Events
        /// <summary>
        /// Occurs when the selected translation changes.
        /// </summary>
        public event EventHandler? SelectedTranslationChanged;
        #endregion

        #region Private Member Declarations
        /// <summary>
        /// The translations list reference.
        /// </summary>
        private TranslationCollection? _translations;
        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="TranslationsDropDown"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public TranslationsDropDown()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TranslationsDropDown"/> class.
        /// </summary>
        /// <param name="translations">
        /// The reference to the <see cref="TranslationCollection"/> instance containing the data.
        /// </param>
        public TranslationsDropDown(TranslationCollection translations) : base()
        {
            _translations = translations;
        }

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            _translations = null;
            base.Dispose(disposing);
        }
        #endregion

        #region Public Properties        
        /// <summary>
        /// Gets the reference to the currently selected translation.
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
                if ((SelectedIndex < Items.Count) && (SelectedIndex > -1))
                        return (Translation?)Items[SelectedIndex];
                else
                    return null;
            }
        }

        /// <summary>
        /// Gets or sets the reference to the list of translations to display.
        /// </summary>
        /// <value>
        /// The <see cref="Translations"/> collection instance, or <b>null</b>.
        /// </value>
        [Browsable(false),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TranslationCollection? Translations
        {
            get => _translations;
            set
            {
                Items.Clear();
                _translations = value;
                InitializeDataContent();
                Invalidate();
            }
        }
        #endregion

        #region Protected Method Overrides
        /// <summary>
        /// Assigns the event handlers for the controls on the dialog.
        /// </summary>
        protected override void AssignEventHandlers()
        {

        }

        /// <summary>
        /// Removes the event handlers for the controls on the dialog.
        /// </summary>
        protected override void RemoveEventHandlers()
        {

        }

        /// <summary>
        /// Initializes the control and dialog state according to the form data.
        /// </summary>
        protected override void InitializeDataContent()
        {
            Items.Clear();
            if (_translations != null)
            {
                foreach (Translation translation in _translations)
                {
                    if (translation.Name != "Empty Template")
                    {
                        Items.Add(translation);
                    }
                }
                if (Items.Count > 0)
                    SelectedIndex = 0;
            }
        }

        /// <summary>
        /// Raises the <see cref="SelectedIndexChanged" /> event.
        /// </summary>
        /// <param name="e">An <see cref="EventArgs" /> that contains the event data.</param>
        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
            OnSelectedTranslationChanged(e);
        }

        /// <summary>
        /// Sets the state of the UI before the data content is loaded.
        /// </summary>
        public override void SetPreloadState()
        {
            Cursor = Cursors.WaitCursor;
            Enabled = false;
            Application.DoEvents();
        }

        /// <summary>
        /// Sets the state of the UI after the data content is loaded.
        /// </summary>
        public override void SetPostloadState()
        {
            Cursor = Cursors.Default;
            Enabled = true;
        }
        #endregion

        #region Public Methods / Functions
        /// <summary>
        /// Updates the contents of the drop-down.
        /// </summary>
        public void UpdateContents()
        {
            SetPreloadState();
            InitializeDataContent();
            SetPostloadState();
        }
        #endregion

        #region Event Methods
        /// <summary>
        /// Raises the <see cref="SelectedTranslationChanged" /> event.
        /// </summary>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void OnSelectedTranslationChanged(EventArgs e)
        {
            ContinueInMainThread(() =>
            {
                SelectedTranslationChanged?.Invoke(this, e);
            });
        }
        #endregion
    }
}