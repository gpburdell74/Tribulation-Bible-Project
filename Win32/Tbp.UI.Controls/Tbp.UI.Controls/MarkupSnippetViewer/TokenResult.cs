namespace Tbp.UI.Controls.MarkupSnippetViewer
{
    /// <summary>
    /// Contains the result of parsing a token value in a string.
    /// </summary>
    internal sealed class TokenResult
    {
        #region Constructor / Dispose Methods		
        /// <summary>
        /// Initializes a new instance of the <see cref="TokenResult"/> class.
        /// </summary>
        public TokenResult()
        {

        }
        #endregion

        #region Public Properties		
        /// <summary>
        /// Gets or sets a value indicating whether this token is part of a closing markup tag.
        /// </summary>
        /// <remarks>
        /// When <b>true</b>, this instance represents the closing part of a markup tag, such as 
        /// "</a>" or "</b>", etc.  Otherwise it represents the opening tag marker such as "<a>", or "<b>".
        /// </remarks>
        /// <value>
        ///   <c>true</c> if this instance indicates a part of a closing markup tag.; otherwise, <c>false</c>.
        /// </value>
        public bool IsClosingTag { get; set; }
        /// <summary>
        /// Indicates the next position in the parent string at which to resume reading data.
        /// </summary>
        /// <value>
        /// An integer indicating the ordinal index of a character position in the string.
        /// </value>
        public int NewPosition { get; set; }
        /// <summary>
        /// Gets or sets the token value.
        /// </summary>
        /// <value>
        /// A <see cref="SupportedToken"/> enumerated value indicating the token being represented.
        /// </value>
        public SupportedToken Token { get; set; }
        #endregion
    }
}
