namespace Tbp.UI.Controls.MarkupSnippetViewer
{
    /// <summary>
    /// Lists the types of mark-up tokens that are supported by the parser.
    /// </summary>
    public enum SupportedToken
    {
        /// <summary>
        /// Indicates the token was not parsed correctly.
        /// </summary>
        NoneOrUnknown = 0,
        /// <summary>
        /// Indicates the bold (<b></b>) mark-up token.
        /// </summary>
        Bold = 1,
        /// <summary>
        /// Indicates the italic (<i></i>) mark-up token.
        /// </summary>
        Italic = 2,
        /// <summary>
        /// Indicates the underline (<u></u>) mark-up token.
        /// </summary>
        Underline = 3,
        /// <summary>
        /// Indicates the line break (<br/>) mark-up token.
        /// </summary>
        Newline = 4
    }
}
