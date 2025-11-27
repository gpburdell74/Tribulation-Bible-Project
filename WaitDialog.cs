using Adaptive.Intelligence.Shared.UI;

namespace Tbp.UI.Win32
{
    /// <summary>
    /// Provides a dialog to notify the user the system is busy.
    /// </summary>
    /// <seealso cref="AdaptiveDialogBase" />
    public partial class WaitDialog : AdaptiveDialogBase
    {
        public WaitDialog()
        {
            InitializeComponent();
            Cursor = Cursors.WaitCursor;
            BackgroundPanel.Cursor = Cursors.WaitCursor;
            PleaseWaitLabel.Cursor = Cursors.WaitCursor;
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
    }
}
