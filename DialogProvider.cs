using System.Windows.Forms.Design;
using Tbp.Model;
using Tbp.UI.Win32.Chapters;

namespace Tbp.UI.Win32
{
    /// <summary>
    /// Provides the static methods and functions for using Common Dialogs.
    /// </summary>
    public static class DialogProvider
    {
        #region Private Member Declarations
        private const string ExtensionDb = "db";
        private const string FilterDb = "Bible DB Files (*.db)|*.db|All files (*.*)|*.*";
        private const string DefaultFileName = "Bible.db";

        private const string TitleOpenFile = "Open Bible Database File";
        private const string TitleSaveFile = "Save Bible Database File As";
        private const string TitleNewFile = "Create New Bible Database File";

        #endregion

        /// <summary>
        /// Displays a dialog to allow a user to select a book.
        /// </summary>
        /// <param name="oldTestament">
        /// The reference to the <see cref="Testament"/> instance containing the Old Testament books.
        /// </param>
        /// <param name="newTestament">
        /// The reference to the <see cref="Testament"/> instance containing the New Testament books.
        /// </param>
        /// <returns>
        /// A <see cref="Book"/> instance selected by the user, or <b>null</b> if the user cancels.
        /// </returns>
        public static Book? SelectBook(Testament? oldTestament, Testament? newTestament)
        {
            Book? selectedBook = null;

            if (oldTestament != null && oldTestament.Books != null &&
                newTestament != null && newTestament.Books != null)
            {
                // Ensure the lists are in the correct order.
                BookCollection oldTestamentBooks = oldTestament.Books.InOrder();
                BookCollection newTestamentBooks = newTestament.Books.InOrder();

                // Show the dialog.
                SelectBookDialog dialog = new SelectBookDialog(oldTestamentBooks, newTestamentBooks);
                DialogResult result = dialog.ShowDialog();
                if (result == DialogResult.OK)
                {
                    selectedBook = dialog.SelectedBook;
                }

                // Clear and return.
                dialog.Dispose();
                oldTestamentBooks.Clear();
                newTestamentBooks.Clear();
            }
            return selectedBook;
        }

        /// <summary>
        /// Displays a dialog to allow a user to select a chapter.
        /// </summary>
        /// <param name="book">
        /// The reference to the <see cref="Book"/> instance containing the chapters.
        /// </param>
        /// <returns>
        /// A <see cref="Chapter"/> instance selected by the user, or <b>null</b> if the user cancels.
        /// </returns>
        public static Chapter? SelectChapter(Book? book)
        {
            Chapter? selectedChapter = null;

            if (book != null && book.Chapters != null)
            {
                // Show the dialog.
                SelectChapterDialog dialog = new SelectChapterDialog(book);
                DialogResult result = dialog.ShowDialog();
                if (result == DialogResult.OK)
                {
                    selectedChapter = dialog.SelectedChapter;
                }

                // Clear and return.
                dialog.Dispose();
            }
            return selectedChapter;
        }
        /// <summary>
        /// Provides the open File dialog to the user in order to select a file to be opened.
        /// </summary>
        /// <param name="lastFileName">
        /// An optional parameter suggesting the last file name.
        /// </param>
        /// <returns>
        /// A string containing the fully-qualified path and name of the file to be opened, 
        /// or <b>null</b> if the user canceled the operation.
        /// </returns>
        public static string? SelectDatabaseFileToOpen(string? lastFileName = null)
        {
            string defaultFileName = DefaultFileName;
            if (!string.IsNullOrEmpty(lastFileName))
                defaultFileName = lastFileName;

            OpenFileDialog dialog = new OpenFileDialog
            {
                AddExtension = true,
                AutoUpgradeEnabled = true,
                AddToRecent = true,
                CheckFileExists = true,
                CheckPathExists = true,
                DefaultExt = ExtensionDb,
                FileName = defaultFileName,
                Filter = FilterDb,
                Multiselect = false,
                SupportMultiDottedExtensions = true,
                Title = TitleOpenFile
            };

            string? fileName = null;
            DialogResult result = dialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                fileName = dialog.FileName;
            }
            dialog.Dispose();
            return fileName;
        }

        /// <summary>
        /// Provides the Save Asd File dialog to the user in order to select a file to be saved.
        /// </summary>
        /// <param name="isNew">
        /// A value indicating whether a new file is being created (true), or an existing file is being
        /// saved under another name.
        /// </param>
        /// <param name="lastFileName">
        /// An optional parameter suggesting the last file name.
        /// </param>
        /// <returns>
        /// A string containing the fully-qualified path and name of the file to be saved, 
        /// or <b>null</b> if the user canceled the operation.
        /// </returns>
        public static string? SelectDatabaseFileToSaveAs(bool isNew, string? lastFileName = null)
        {
            string defaultFileName = DefaultFileName;
            if (!string.IsNullOrEmpty(lastFileName))
                defaultFileName = lastFileName;

            string title = isNew ? TitleNewFile : TitleSaveFile;

            SaveFileDialog dialog = new SaveFileDialog
            {
                AddExtension = true,
                AutoUpgradeEnabled = true,
                AddToRecent = true,
                CheckWriteAccess = true,
                DefaultExt = ExtensionDb,
                Filter = FilterDb,
                SupportMultiDottedExtensions = true,
                Title = title
            };
            if (!string.IsNullOrEmpty(lastFileName))
                dialog.FileName = lastFileName;

            string? fileName = null;
            DialogResult result = dialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                fileName = dialog.FileName;
            }
            dialog.Dispose();
            return fileName;
        }
    }
}
