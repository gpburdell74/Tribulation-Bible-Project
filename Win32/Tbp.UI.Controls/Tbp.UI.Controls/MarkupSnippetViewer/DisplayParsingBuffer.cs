using Adaptive.Intelligence.Shared;
using System.Drawing;
using System.Text;

namespace Tbp.UI.Controls.MarkupSnippetViewer
{
    /// <summary>
    /// Provides a container for specially-formatted text content, used to dynamically render text.
    /// </summary>
    /// <seealso cref="DisposableObjectBase" />
    public sealed class DisplayParsingBuffer : DisposableObjectBase
    {
        #region Private Member Declarations		
        /// <summary>
        /// The font to use when drawing the text.
        /// </summary>
        private Font? _font;
        /// <summary>
        /// The buffer to contain the text.
        /// </summary>
        private StringBuilder? _buffer;
        #endregion

        #region Constructor / Dispose Methods		
        /// <summary>
        /// Initializes a new instance of the <see cref="DisplayParsingBuffer"/> class.
        /// </summary>
        /// <param name="baseFont"></param>
        public DisplayParsingBuffer()
        {
            _buffer = new StringBuilder(1000);
        }
        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><b>true</b> to release both managed and unmanaged resources;
        /// <b>false</b> to release only unmanaged resources.</param>
        protected override void Dispose(bool disposing)
        {
            if (!IsDisposed && disposing)
            {
                _font?.Dispose();
                _buffer?.Clear();
            }

            _font = null;
            _buffer = null;
            base.Dispose(disposing);
        }
        #endregion

        #region Public Properties		
        /// <summary>
        /// Gets the reference to the font instance to use.
        /// </summary>
        /// <value>
        /// The <see cref="Font"/> instance to be used for drawing.
        /// </value>
        public Font Font => _font!;
        /// <summary>
        /// Gets the text contained in the buffer
        /// </summary>
        /// <value>
        /// A string containing the text to be drawn.
        /// </value>
        public string Text
        {
            get
            {
                if (_buffer == null)
                    return string.Empty;
                else
                    return _buffer.ToString();
            }
        }
        #endregion

        #region Public Methods / Functions		
        /// <summary>
        /// Adds the character to the current text buffer.
        /// </summary>
        /// <param name="character">
        /// The <see cref="char"/> representing the character to be appended.
        /// </param>
        public void AddCharacter(char character)
        {
            if (_buffer == null)
                _buffer = new StringBuilder(1000);
            _buffer.Append(character);
        }
        /// <summary>
        /// Sets the font based on the provided settings.
        /// </summary>
        /// <param name="baseFont">
        /// The base <see cref="Font"/> to derive the instance's font from.
        /// </param>
        /// <param name="bold">
        /// <b>true</b> if the text is to be bolded.
        /// </param>
        /// <param name="italic">
        /// <b>true</b> if the text is to be italicized.
        /// </param>
        /// <param name="underline">
        /// <b>true</b> if the text is to be underlined.
        /// </param>
        public void SetFont(Font baseFont, bool bold, bool italic, bool underline)
        {
            // Create the specied font style.
            FontStyle style = FontStyle.Regular;
            if (bold)
                style |= FontStyle.Bold;
            if (italic)
                style |= FontStyle.Italic;
            if (underline)
                style |= FontStyle.Underline;

            // Create the font instance.
            _font?.Dispose();
            _font = new Font(baseFont.FontFamily, baseFont.Size, style);
        }
        #endregion

        #region Private Methods / Functions
        #endregion
    }
}
