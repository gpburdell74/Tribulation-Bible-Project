using Adaptive.Intelligence.Shared.IO;

namespace Tbp.IO
{
    /// <summary>
    /// Provides the factory instance for DI-ing a reader or writer into the consuming class.
    /// </summary>
    public static class IoFactory
    {
        /// <summary>
        /// Creates the reader object for the specified stream in the specified mode.
        /// </summary>
        /// <param name="sourceStream">
        /// The source <see cref="Stream"/> instance to read from.
        /// </param>
        /// <param name="mode">
        /// An <see cref="IoMode"/> enumerated value indicating the mode of I/O and which implementation to use.
        /// The mode.</param>
        /// <returns>
        /// An <see cref="ISafeBinaryReader"/> instance.
        /// </returns>
        /// <exception cref="System.NotImplementedException">Encrypted IO mode is not implemented yet.</exception>
        public static ISafeBinaryReader? CreateReader(Stream sourceStream, IoMode mode)
        {
            ISafeBinaryReader? reader = null;

            switch (mode)
            {
                case IoMode.NotSpecifiedOrDefault:
                case IoMode.ClearText:
                    reader = new SafeBinaryReader(sourceStream);
                    break;

                case IoMode.Encrypted:
                    throw new NotImplementedException("Encrypted IO mode is not implemented yet.");

                default:
                    break;
            }
            return reader;
        }

        /// <summary>
        /// Creates the writer object for the specified stream in the specified mode.
        /// </summary>
        /// <param name="sourceStream">
        /// The source <see cref="Stream"/> instance to write to.
        /// </param>
        /// <param name="mode">
        /// An <see cref="IoMode"/> enumerated value indicating the mode of I/O and which implementation to use.
        /// The mode.</param>
        /// <returns>
        /// An <see cref="ISafeBinaryWriter"/> instance.
        /// </returns>
        /// <exception cref="System.NotImplementedException">Encrypted IO mode is not implemented yet.</exception>

        public static ISafeBinaryWriter? CreateWriter(Stream destinationStream, IoMode mode)
        {
            ISafeBinaryWriter? writer = null;

            switch (mode)
            {
                case IoMode.NotSpecifiedOrDefault:
                case IoMode.ClearText:
                    writer = new SafeBinaryWriter(destinationStream);
                    break;

                case IoMode.Encrypted:
                    throw new NotImplementedException("Encrypted IO mode is not implemented yet.");

                default:
                    break;
            }
            return writer;
        }
    }
}
