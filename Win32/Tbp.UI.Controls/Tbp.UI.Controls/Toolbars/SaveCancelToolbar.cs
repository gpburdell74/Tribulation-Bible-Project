using Adaptive.Intelligence.Shared.UI;
using System.ComponentModel;

namespace Tbp.UI.Controls.Toolbars
{
    /// <summary>
    /// Provides a tool bar with Save and Cancel buttons.
    /// </summary>
    /// <seealso cref="AdaptiveControlBase" />
    public partial class SaveCancelToolbar : AdaptiveControlBase
    {
        #region Public Events
        /// <summary>
        /// Occurs when the Save button is clicked.
        /// </summary>
        public event EventHandler? SaveClicked;

        /// <summary>
        /// Occurs when the Cancel button is clicked.
        /// </summary>
        public event EventHandler? CancelClicked;
        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="SaveCancelToolbar"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public SaveCancelToolbar()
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

        #region Public Properties
        /// <summary>
        /// Gets or sets a value indicating whether the Cancel button is enabled.
        /// </summary>
        /// <value>
        /// <b>true</b> if the button is enabled; otherwise, returns <b>false</b>.
        /// </value>
        [Browsable(true),
            DesignerSerializationVisibility(DesignerSerializationVisibility.Visible),
            Category("Appearance"),
            Description("Sets the button to enabled or disabled.")]
        public bool CancelButtonEnabled
        {
            get => SaveButton.Enabled;
            set
            {
                SaveButton.Enabled = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the text displayed on the Cancel button.
        /// </summary>
        /// <value>
        /// A string containing the text to be displayed.
        /// </value>
        [Browsable(true),
            DesignerSerializationVisibility(DesignerSerializationVisibility.Visible),
            Category("Appearance"),
            Description("The text displayed on the Cancel button.")]
        public string CancelButtonText
        {
            get => SaveButton.Text;
            set
            {
                SaveButton.Text = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Cancel button is visible.
        /// </summary>
        /// <value>
        /// <b>true</b> to show the Cancel button; otherwise, <b>false</b> to hide the Cancel button.
        /// </value>
        [Browsable(true),
            DesignerSerializationVisibility(DesignerSerializationVisibility.Visible),
            Category("Appearance"),
            Description("Sets the button to enabled or disabled.")]
        public bool CancelButtonVisible
        {
            get => SaveButton.Visible;
            set
            {
                SaveButton.Visible = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Save button is enabled.
        /// </summary>
        /// <value>
        /// <b>true</b> if the button is enabled; otherwise, returns <b>false</b>.
        /// </value>
        [Browsable(true),
            DesignerSerializationVisibility(DesignerSerializationVisibility.Visible),
            Category("Appearance"),
            Description("Sets the button to enabled or disabled.")]
        public bool SaveButtonEnabled
        {
            get => SaveButton.Enabled;
            set
            {
                SaveButton.Enabled = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the text displayed on the Save button.
        /// </summary>
        /// <value>
        /// A string containing the text to be displayed.
        /// </value>
        [Browsable(true),
            DesignerSerializationVisibility(DesignerSerializationVisibility.Visible),
            Category("Appearance"),
            Description("The text displayed on the Save button.")]
        public string SaveButtonText
        {
            get => SaveButton.Text;
            set
            {
                SaveButton.Text = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the Save button is visible.
        /// </summary>
        /// <value>
        /// <b>true</b> to show the Save button; otherwise, <b>false</b> to hide the Save button.
        /// </value>
        [Browsable(true),
            DesignerSerializationVisibility(DesignerSerializationVisibility.Visible),
            Category("Appearance"),
            Description("Sets the button to enabled or disabled.")]
        public bool SaveButtonVisible
        {
            get => SaveButton.Visible;
            set
            {
                SaveButton.Visible = value;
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
            base.AssignEventHandlers();
            CancelButton.Click += HandleCancelClicked;
            SaveButton.Click += HandleSaveClicked;
        }

        /// <summary>
        /// Removes the event handlers for the controls on the dialog.
        /// </summary>
        protected override void RemoveEventHandlers()
        {
            CancelButton.Click -= HandleCancelClicked;
            SaveButton.Click -= HandleSaveClicked;
            base.RemoveEventHandlers();
        }
        #endregion

        #region Private Event Methods
        /// <summary>
        /// Raises the <see cref="CancelClicked" /> event.
        /// </summary>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void OnCancelClicked(EventArgs e)
        {
            ContinueInMainThread(() =>
            {
                CancelClicked?.Invoke(this, e);
            });
        }

        /// <summary>
        /// Raises the <see cref="SaveClicked" /> event.
        /// </summary>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void OnSaveClicked(EventArgs e)
        {
            ContinueInMainThread(() =>
            {
                SaveClicked?.Invoke(this, e);
            });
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
            OnCancelClicked(e);
        }

        /// <summary>
        /// Handles the event when the Save button is clicked.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void HandleSaveClicked(object? sender, EventArgs e)
        {
            OnSaveClicked(e);
        }
        #endregion
    }
}
