namespace Tbp.IO
{
    /// <summary>
    /// Lists the types of I/O mode to be used.
    /// </summary>
    public enum IoMode
    {
        /// <summary>
        /// Indicates the I/O mode was not specified.
        /// </summary>
        NotSpecifiedOrDefault = 0,

        /// <summary>
        /// Indicates a clear text / clear data (non-encrypted) mode.
        /// </summary>
        ClearText = 1,

        /// <summary>
        /// Indicates cryptographic mode.
        /// </summary>
        Encrypted = 2
    }
}
