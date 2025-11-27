using System.Drawing;
using System.Text;

namespace Tbp.UI.Controls.MarkupSnippetViewer
{
    /// <summary>
    /// Contains and manages a list of <see cref="DisplayParsingBuffer"/> instances.
    /// </summary>
    /// <seealso cref="List{T}" />
    public sealed class DisplayParsingBufferCollection : List<DisplayParsingBuffer>
    {
        #region Private Member Declarations
        private const char OpenTag = '<';
        private const char CloseTag = '>';
        private const char ClosingMarker = '/';
        private const char CarriageReturn = '\r';

        private const string TokenBold = "b";
        private const string TokenItalic = "i";
        private const string TokenUnderline = "u";
        private const string TokenNewLine = "br";

        #endregion

        #region Constructor(s)		
        /// <summary>
        /// Initializes a new instance of the <see cref="DisplayParsingBufferCollection"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public DisplayParsingBufferCollection()
        {
        }
        #endregion

        #region Public Methods / Functions		
        /// <summary>
        /// Ensures each <see cref="DisplayParsingBuffer"/> instance in the collection is disposed
        /// before the collection is cleared.
        /// </summary>
        public void ClearAndDispose()
        {
            foreach (DisplayParsingBuffer item in this)
                item.Dispose();
            Clear();
        }
        /// <summary>
        /// Parses the specified original text into the collection contents.
        /// </summary>
        /// <remarks>
        /// When the text is parsed, the collection is populated with the results of the parsing operation.
        /// </remarks>
        /// <param name="originalText">
        /// A string containing the original text to be parsed.
        /// </param>
        /// <param name="baseFont">
        /// The base <see cref="Font"/> containing the basic font settings to be used.
        /// </param>
        public void Parse(Font baseFont, string originalText)
        {
            // Remove old content.
            Clear();

            int length = originalText.Length;
            if (length > 0)
            {
                // Font style flags.
                bool isBold = false;
                bool isItalic = false;
                bool isUnderline = false;

                // Create a new buffer to hold the current text.
                DisplayParsingBuffer current = new DisplayParsingBuffer();
                current.SetFont(baseFont, isBold, isItalic, isUnderline);

                // Parse the text with a single read-through.
                int pos = 0;
                do
                {
                    // Read each character to determine the content.
                    char nextChar = originalText[pos];

                    // For each "Normal" character, just append to the current buffer.
                    if (nextChar != OpenTag)
                    {
                        current.AddCharacter(nextChar);
                        pos++;
                    }
                    else
                    {
                        // Read and then process the tag following the open tag character.
                        TokenResult result = ReadNextToken(originalText, pos);
                        switch (result.Token)
                        {
                            case SupportedToken.Italic:
                                // Store the current buffer and ensure the font settings are set.
                                Add(current);
                                current.SetFont(baseFont, isBold, isItalic, isUnderline);

                                // Modify the styling settings and create a new buffer instance.
                                isItalic = !result.IsClosingTag;
                                current = new DisplayParsingBuffer();
                                current.SetFont(baseFont, isBold, isItalic, isUnderline);
                                break;

                            case SupportedToken.Bold:
                                // Store the current buffer and ensure the font settings are set.
                                Add(current);
                                current.SetFont(baseFont, isBold, isItalic, isUnderline);

                                // Modify the styling settings and create a new buffer instance.
                                isBold = !result.IsClosingTag;
                                current = new DisplayParsingBuffer();
                                current.SetFont(baseFont, isBold, isItalic, isUnderline);
                                break;

                            case SupportedToken.Underline:
                                // Store the current buffer and ensure the font settings are set.
                                Add(current);
                                current.SetFont(baseFont, isBold, isItalic, isUnderline);

                                // Modify the styling settings and create a new buffer instance.
                                isUnderline = !result.IsClosingTag;
                                current = new DisplayParsingBuffer();
                                current.SetFont(baseFont, isBold, isItalic, isUnderline);
                                break;

                            case SupportedToken.Newline:
                                // No style changes - no need to create a new buffer.
                                // Just a new line.
                                current.AddCharacter(CarriageReturn);
                                break;

                            default:
                                break;
                        }

                        // Set the new position.
                        pos = result.NewPosition;

                    }
                } while (pos < length);
                Add(current);
            }
        }
        #endregion

        #region Private Methods / Functions		
        /// <summary>
        /// Reads the next token from the provided text.
        /// </summary>
        /// <remarks>
        /// This method assumes the position specified is at an open tag character ('<').
        /// </remarks>
        /// <param name="text">
        /// A string containing the text being parsed.
        /// </param>
        /// <param name="currentPos">
        /// An integer indicating the current position in the text.
        /// </param>
        /// <returns>
        /// A <see cref="TokenResult"/> instance containing the result of reading/parsing the token.
        /// </returns>
        private static TokenResult ReadNextToken(string text, int currentPos)
        {
            // Create buffer to store the token name - may be more than 1 character.
            StringBuilder tokenBuffer = new StringBuilder();
            bool isClosing = false;
            bool done = false;
            int length = text.Length;
            currentPos++;

            // Start at the position after the open tag character.
            //
            // Iterate until the ending tag marker (">") is found or the end of the string is reached.
            do
            {
                char nextChar = text[currentPos];
                switch (nextChar)
                {
                    // This is the "/" character, indicating a closing tag - as in "</sometoken>".
                    case ClosingMarker:
                        isClosing = true;
                        break;

                    // This is the tag closing token, for both opening and closing tags.
                    case CloseTag:
                        done = true;
                        break;

                    // All other characters go into the buffer.
                    default:
                        tokenBuffer.Append(nextChar);
                        break;
                }
                currentPos++;
            } while (!done && currentPos < length);

            // Create the result object and parse the token buffer to the correct enumeration value.
            TokenResult result = new TokenResult
            {
                IsClosingTag = isClosing,
                NewPosition = currentPos
            };
            switch (tokenBuffer.ToString().ToLower().Trim())
            {
                case TokenBold:
                    result.Token = SupportedToken.Bold;
                    break;

                case TokenItalic:
                    result.Token = SupportedToken.Italic;
                    break;

                case TokenUnderline:
                    result.Token = SupportedToken.Underline;
                    break;

                case TokenNewLine:
                    result.Token = SupportedToken.Newline;
                    break;

                default:
                    result.Token = SupportedToken.NoneOrUnknown;
                    break;
            }

            return result;
        }
        #endregion

    }
}
