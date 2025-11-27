using Adaptive.Intelligence.Shared.UI;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Tbp.UI.Controls.MarkupSnippetViewer
{
    /// <summary>
    /// Provides a control for displaying text containing basic markup content.
    /// </summary>
    /// <seealso cref="AdaptiveControlBase" />
    public partial class MarkupSnippetViewerControl : AdaptiveControlBase
    {
        #region Constructor / Dispose Methods		
        /// <summary>
        /// Initializes a new instance of the <see cref="MarkupSnippetViewerControl"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public MarkupSnippetViewerControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.Opaque, false);
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        }
        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (!IsDisposed && disposing)
            {
            }

            base.Dispose(disposing);
        }
        #endregion

        #region Public Properties
        [Bindable(false)]
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public new string Text
        {
            get
            {
                return base.Text;
            }
            set
            {
                base.Text = value;
                Invalidate();
            }
        }
        #endregion

        #region Protected Method Overrides		
        /// <summary>
        /// Raises the <see cref="E:System.Windows.Forms.Control.Paint" /> event.
        /// </summary>
        /// <param name="e">A <see cref="T:System.Windows.Forms.PaintEventArgs" /> that contains the event data.</param>
        protected override void OnPaint(PaintEventArgs e)
        {
            // Set the graphic object drawing quality.
            Graphics g = e.Graphics;
            g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Parse the Text content.
            DisplayParsingBufferCollection bufferList = new DisplayParsingBufferCollection();
            bufferList.Parse(base.Font, Text);

            int x = 5;
            int y = 5;
            int maxWidth = Width - 10;

            for (int count = 0; count < bufferList.Count; count++)
            {
                // Process each parsed buffer.  Each one may require a different font.
                DisplayParsingBuffer buffer = bufferList[count];

                // Separate each text buffer into an array of words, so we can draw each word at 
                // the correct locations.

                string[] words = buffer.Text.Split(new char[] { ' ', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string word in words)
                {
                    // Measure each word size, in order to determine the appropriate X, Y location.
                    bool isVerseNumber = true;
                    foreach(char c in word)
                    {
                        if (!char.IsDigit(c))
                            isVerseNumber = false;
                    }
                    Font font = buffer.Font;
                    string wordWithSpace;
                    if (isVerseNumber)
                    {
                        wordWithSpace = word + ". ";
                        font = new Font(font.FontFamily, font.Size, FontStyle.Bold);
                    }
                    else
                    {
                        wordWithSpace = word + " ";
                    }

                    Size size = g.MeasureString(wordWithSpace, font).ToSize();

                    // If the word is too long to fit on the current line, move to the next line.
                    if (x + size.Width > maxWidth)
                    {
                        x = 5;
                        y += size.Height + 2;
                    }

                    // Draw the word and move to the next space.
                    TextRenderer.DrawText(g, wordWithSpace, font, new Point(x, y), ForeColor);
                    x += size.Width + 2;
                }

            }

            bufferList.ClearAndDispose();
        }
        #endregion


    }
}
