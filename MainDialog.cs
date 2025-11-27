using Adaptive.Intelligence.Shared.IO.MRU;
using Adaptive.Intelligence.Shared.UI;
using System.Runtime.Versioning;
using Tbp.DataAccess.Enumerations;
using Tbp.Model;
using Tbp.UI.Win32.Chapters;
using Tbp.UI.Win32.Translations;

namespace Tbp.UI.Win32
{
#pragma warning disable CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
    /// <summary>
    /// Provides the central dialog for the application.
    /// </summary>
    /// <seealso cref="AdaptiveDialogBase" />
    [SupportedOSPlatform("windows")]
    public partial class MainDialog : AdaptiveDialogBase
    {
        #region Private Member Declarations
        /// <summary>
        /// The MRU file name.
        /// </summary>
        private const string MRU_FILE = "Bible.mru";
        /// <summary>
        /// The business object manager instance.
        /// </summary>
        private BibleManager? _manager;
        /// <summary>
        /// The translations list reference.
        /// </summary>
        private TranslationCollection? _translations;
        /// <summary>
        /// The testaments list reference.
        /// </summary>
        private TestamentCollection? _testaments;
        /// <summary>
        /// The wait dialog to display.
        /// </summary>
        private WaitDialog? _waitDialog;

        /// <summary>
        /// The last file name used.
        /// </summary>
        private string? _lastFileName;
        /// <summary>
        /// The msot recently used provider.
        /// </summary>
        private MruFileProvider? _mruProvider;

        private List<ToolStripItem> _mruMenuItems;
        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="MainDialog"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public MainDialog()
        {
            InitializeComponent();
            _mruProvider = new MruFileProvider(MRU_FILE, true);
            _mruProvider.Load();

            if (_mruProvider.EntryCount > 0)
                _lastFileName = _mruProvider.GetEntry(0)?.FileName;
            _mruMenuItems = new List<ToolStripItem>();
        }

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (!IsDisposed && disposing)
            {
                _mruMenuItems?.Clear();
                _mruProvider?.Save();
                _mruProvider?.Dispose();
                _manager?.Dispose();
                components?.Dispose();
                _waitDialog?.Dispose();
            }

            _mruMenuItems = null;
            _mruProvider = null;
            _waitDialog = null;
            _manager = null;
            _testaments = null;
            _translations = null;
            components = null;
            _lastFileName = null;
            base.Dispose(disposing);
        }
        #endregion

        #region Protected Method Overrides
        /// <summary>
        /// Assigns the event handlers for the controls on the dialog.
        /// </summary>
        protected override void AssignEventHandlers()
        {
            // File Menu
            FileMenuNew.Click += HandleFileMenuNewClicked;
            FileMenuOpen.Click += HandleFileMenuOpenClicked;
            FileMenuClose.Click += HandleFileMenuCloseClicked;
            FileMenuSave.Click += HandleFileMenuSaveClicked;
            FileMenuSaveAs.Click += HandleFileMenuSaveAsClicked;
            FileMenuExit.Click += HandleFileMenuExitClicked;

            // Edit Menu
            EditMenuTranslationsAddNew.Click += HandleAddNewTranslationClicked;
            EditMenuTranslationsEdit.Click += HandleEditTranslationClicked;
            EditMenuTranslationsDelete.Click += HandleDeleteTranslationClicked;
            EditMenuBooks.Click += HandleEditBooksClicked;
            EditMenuChapters.Click += HandleEditChaptersClicked;

            // Toolbar
            ToolbarNew.Click += HandleFileMenuNewClicked;
            ToolbarOpen.Click += HandleFileMenuOpenClicked;
            ToolbarSave.Click += HandleFileMenuSaveClicked;

            // Translation List
            TranslationList.SelectedTranslationChanged += HandleTranslationChanged;

            // Tree View
            BibleTreeView.TestamentSelected += HandleTestamentSelected;
            BibleTreeView.BookSelected += HandleBookSelected;
            BibleTreeView.ChapterSelected += HandleChapterSelected;
        }

        /// <summary>
        /// Removes the event handlers for the controls on the dialog.
        /// </summary>
        protected override void RemoveEventHandlers()
        {
            // File Menu
            FileMenuNew.Click -= HandleFileMenuNewClicked;
            FileMenuOpen.Click -= HandleFileMenuOpenClicked;
            FileMenuClose.Click -= HandleFileMenuCloseClicked;
            FileMenuSave.Click -= HandleFileMenuSaveClicked;
            FileMenuSaveAs.Click -= HandleFileMenuSaveAsClicked;
            FileMenuExit.Click -= HandleFileMenuExitClicked;

            // Edit Menu
            EditMenuTranslationsAddNew.Click -= HandleAddNewTranslationClicked;
            EditMenuTranslationsEdit.Click -= HandleEditTranslationClicked;
            EditMenuTranslationsDelete.Click -= HandleDeleteTranslationClicked;
            EditMenuBooks.Click -= HandleEditBooksClicked;
            EditMenuChapters.Click -= HandleEditChaptersClicked;

            // Toolbar
            ToolbarNew.Click -= HandleFileMenuNewClicked;
            ToolbarOpen.Click -= HandleFileMenuOpenClicked;
            ToolbarSave.Click -= HandleFileMenuSaveClicked;

            // Translation List
            TranslationList.SelectedTranslationChanged -= HandleTranslationChanged;

            // Tree View
            BibleTreeView.TestamentSelected -= HandleTestamentSelected;
            BibleTreeView.BookSelected -= HandleBookSelected;
            BibleTreeView.ChapterSelected -= HandleChapterSelected;
        }

        /// <summary>
        /// Sets the state of the UI controls before the data content is loaded.
        /// </summary>
        protected override void SetPreLoadState()
        {
            Cursor = Cursors.WaitCursor;
            ExplorerPanel.Enabled = false;
            ContentPanel.Enabled = false;
            ResultsPanel.Enabled = false;
            SuspendLayout();
        }

        /// <summary>
        /// Sets the state of the UI controls after the data content is loaded.
        /// </summary>
        protected override void SetPostLoadState()
        {
            Cursor = Cursors.Default;
            ExplorerPanel.Enabled = true;
            ContentPanel.Enabled = true;
            ResultsPanel.Enabled = true;
            ResumeLayout();
            _waitDialog?.Close();
            _waitDialog?.Dispose();
            _waitDialog = null;
        }

        /// <summary>
        /// When implemented in a derived class, sets the display state for the controls on the dialog based on
        /// current conditions.
        /// </summary>
        /// <remarks>
        /// This is called by <see cref="M:Adaptive.Intelligence.Shared.UI.AdaptiveDialogBase.SetState" /> after <see cref="M:Adaptive.Intelligence.Shared.UI.AdaptiveDialogBase.SetSecurityState" /> is called.
        /// </remarks>
        protected override void SetDisplayState()
        {
            bool isOpen = _manager != null;

            // File Menu
            FileMenuClose.Visible = isOpen;
            FileMenuDividerB.Visible = isOpen;
            FileMenuSave.Visible = isOpen;
            FileMenuSaveAs.Visible = isOpen;

            // Edit Menu
            EditMenu.Visible = isOpen;

            // Toolbar
            ToolbarSave.Visible = isOpen;
            ToolbarEditBooks.Visible = isOpen;
            ToolbarEditChapters.Visible = isOpen;
            ToolbarEditCommentaries.Visible = isOpen;
            ToolbarEditTranslations.Visible = isOpen;
            ToolbarEditVerses.Visible = isOpen;
            ToolbarManageIndexes.Visible = isOpen;

            // Explorer
            ExplorerPanel.Visible = isOpen;
            ExplorerSplitter.Visible = isOpen;

            // Content
            ContentPanel.Visible = isOpen;
            ContentSplitter.Visible = isOpen;
            ResultsPanel.Visible = isOpen;

            ExplorerPanel.BringToFront();
            ExplorerSplitter.BringToFront();

            ContentPanel.BringToFront();
            ContentSplitter.BringToFront();
            ResultsPanel.BringToFront();

            ChapterViewer.Visible = BibleTreeView.SelectedChapter != null;

            if (!isOpen)
            {
                MainStatus.Text = "(Closed)";
                StatusTranslationLabel.Text = string.Empty;
                StatusTestamentLabel.Text = string.Empty;
                StatusBookLabel.Text = string.Empty;
                StatusChapterLabel.Text = string.Empty;
            }
        }

        /// <summary>
        /// Initializes the control and dialog state according to the form data.
        /// </summary>
        protected override void InitializeDataContent()
        {
            if (_manager != null)
            {
                _translations = _manager.Translations;
                _testaments = _manager.Testaments;

                TranslationList.Translations = _translations;
                BibleTreeView.Testaments = _testaments;
            }
            else
            {
                TranslationList.Translations = null;
                BibleTreeView.Testaments = null;
            }

            AddMruList();
        }
        #endregion

        #region Private Event Handlers

        #region File Menu
        /// <summary>
        /// Handles the even when the File->Exit menu item is clicked.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void HandleFileMenuNewClicked(object? sender, EventArgs e)
        {
            SetPreLoadState();
            string? fileName = DialogProvider.SelectDatabaseFileToSaveAs(true);
            if (!string.IsNullOrEmpty(fileName))
            {
                SetPreLoadStateWithDialog();
                _lastFileName = fileName;
                _mruProvider?.AddEntry(fileName);
                PeformCreateEmptyTemplateDbAsync();
            }
            else
            {
                SetPostLoadState();
                SetState();
            }
        }

        /// <summary>
        /// Handles the even when the File->Exit menu item is clicked.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void HandleFileMenuCloseClicked(object? sender, EventArgs e)
        {
            SetPreLoadState();

            _manager?.Dispose();
            _manager = null;
            SetState();
            SetPostLoadState();
        }

        /// <summary>
        /// Handles the even when the File->Exit menu item is clicked.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void HandleFileMenuOpenClicked(object? sender, EventArgs e)
        {
            string? fileName = DialogProvider.SelectDatabaseFileToOpen(_lastFileName);
            if (fileName != null)
            {
                _lastFileName = fileName;
                _mruProvider?.AddEntry(fileName);
                SetPreLoadStateWithDialog();
                PerformDataLoadAsync(fileName);
            }
            else
            {
                SetState();
                SetPostLoadState();
            }
        }

        /// <summary>
        /// Handles the even when the File->Exit menu item is clicked.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void HandleFileMenuSaveClicked(object? sender, EventArgs e)
        {
            SetPreLoadStateWithDialog();
            PerformSaveOperationAsync();
        }

        /// <summary>
        /// Handles the even when the File->Exit menu item is clicked.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void HandleFileMenuSaveAsClicked(object? sender, EventArgs e)
        {
            SetPreLoadState();
            string? fileName = DialogProvider.SelectDatabaseFileToSaveAs(false, _lastFileName);
            if (!string.IsNullOrEmpty(fileName))
            {
                SetPreLoadStateWithDialog();
                _lastFileName = fileName;
                _mruProvider?.AddEntry(fileName);
                PerformSaveOperationAsync();
            }
            else
            {
                SetPostLoadState();
                SetState();
            }

        }

        /// <summary>
        /// Handles the event when an MRU menu item is clicked.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void HandleMruItemClicked(object? sender, EventArgs e)
        {
            ToolStripMenuItem? item = sender as ToolStripMenuItem;

            if (sender != null && item != null)
            {
                string? fileName = item.Tag as string;
                if (fileName != null)
                {
                    _lastFileName = fileName;
                    SetPreLoadStateWithDialog();
                    PerformDataLoadAsync(_lastFileName);
                }
                else
                {
                    SetPostLoadState();
                    SetState();
                }
            }
            else
            {
                SetPostLoadState();
                SetState();
            }
        }

        /// <summary>
        /// Handles the even when the File->Exit menu item is clicked.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void HandleFileMenuExitClicked(object? sender, EventArgs e)
        {
            SetPreLoadState();
            Close();
        }
        #endregion

        #region Edit Menu
        /// <summary>
        /// Handles the event when the Edit -> Translations -> Add New menu item is clicked.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void HandleAddNewTranslationClicked(object? sender, EventArgs e)
        {
            SetPreLoadState();

            Translation? newTranslation = null;
            AddTranslationDialog dialog = new AddTranslationDialog();
            DialogResult result = dialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                newTranslation = dialog.CreateTranslation();
            }
            dialog.Dispose();

            if (newTranslation == null)
            {
                SetPostLoadState();
                SetState();
            }
            else
            {
                PerformCreateNewTranslationAsync(newTranslation);
            }
        }

        /// <summary>
        /// Handles the event when the Edit -> Translations -> Edit menu item is clicked.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void HandleEditTranslationClicked(object? sender, EventArgs e)
        {
            if (_translations != null)
            {
                SetPreLoadState();

                Translation? selected = null;
                SelectTranslationDialog dialog = new SelectTranslationDialog(_translations);
                DialogResult result = dialog.ShowDialog();
                if (result == DialogResult.OK)
                {
                    selected = dialog.SelectedTranslation;
                }
                dialog.Dispose();
                if (dialog != null && selected != null)
                {
                    EditTranslationDialog editDialog = new EditTranslationDialog(selected);
                    result = editDialog.ShowDialog();
                    editDialog.Dispose();

                    if (result == DialogResult.OK)
                    {
                        SetPreLoadStateWithDialog();
                        TranslationList.UpdateContents();
                        PerformSaveOperationAsync();
                    }
                    else
                    {
                        SetPostLoadState();
                        SetState();
                    }
                }
                else
                {
                    SetPostLoadState();
                    SetState();
                }
            }
            else
            {
                SetPostLoadState();
                SetState();
            }
        }
        /// <summary>
        /// Handles the event when the Edit -> Translations -> Delete menu item is clicked.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void HandleDeleteTranslationClicked(object? sender, EventArgs e)
        {
            if (_translations != null)
            {
                SetPreLoadState();

                Translation? selected = null;
                SelectTranslationDialog dialog = new SelectTranslationDialog(_translations);
                DialogResult result = dialog.ShowDialog();
                if (result == DialogResult.OK)
                {
                    selected = dialog.SelectedTranslation;
                }
                dialog.Dispose();
                if (dialog != null)
                {

                }
            }
            SetPostLoadState();
            SetState();

        }

        /// <summary>
        /// Handles the event when the Edit -> Books menu item is clicked.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void HandleEditBooksClicked(object? sender, EventArgs e)
        {
            if (_testaments != null && _testaments.Count > 1)
            {
                SetPreLoadState();
                Book? selected = DialogProvider.SelectBook(_testaments[0], _testaments[1]);
                if (selected != null)
                {
                    EditBookDialog editDialog = new EditBookDialog(selected);
                    DialogResult result = editDialog.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        // Background Save.
                        if (!string.IsNullOrEmpty(_lastFileName))
                            _manager?.SaveDataAsync(_lastFileName, IO.IoMode.ClearText);
                    }
                }
                SetPostLoadState();
                SetState();
            }
        }


        /// <summary>
        /// Handles the event when the Edit -> Chapters menu item is clicked.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void HandleEditChaptersClicked(object? sender, EventArgs e)
        {
            if (_testaments != null && _testaments.Count > 1)
            {
                SetPreLoadState();
                Book? selectedBook = DialogProvider.SelectBook(_testaments[0], _testaments[1]);
                if (selectedBook != null)
                {
                    Chapter? selectedChapter = DialogProvider.SelectChapter(selectedBook);
                    if (selectedChapter != null)
                    {
                        int translationId = TranslationList.SelectedTranslation.Id;
                        EditChapterDialog editDialog = new EditChapterDialog(selectedChapter, translationId, selectedBook.Name);
                        editDialog.SaveRequested += HandleSaveRequested;
                        editDialog.ShowDialog();
                        editDialog.SaveRequested -= HandleSaveRequested;
                        // Save in the background.
                        _manager.SaveDataAsync(_lastFileName, IO.IoMode.ClearText);
                        editDialog.Dispose();
                    }
                }
                SetPostLoadState();
                SetState();
            }

        }
        #endregion

        /// <summary>
        /// Handles the event when the user selects a different translation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void HandleTranslationChanged(object? sender, EventArgs e)
        {
            Translation? selectedTranslation = TranslationList.SelectedTranslation;
            if (selectedTranslation != null)
            {
                StatusTranslationLabel.Text = selectedTranslation.Name;
                ChapterViewer.Translation = selectedTranslation;
            }
            else
            {
                StatusTranslationLabel.Text = string.Empty;
                ChapterViewer.Translation = null;
            }
        }

        /// <summary>
        /// Handles the event when the user selects a different testament.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void HandleTestamentSelected(object? sender, EventArgs e)
        {
            Testament? selected = BibleTreeView.SelectedTestament;
            if (selected != null)
            {
                StatusTestamentLabel.Text = selected.Name;
            }
            else
            {
                StatusTestamentLabel.Text = string.Empty;
            }
        }

        /// <summary>
        /// Handles the event when the user selects a different Book.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void HandleBookSelected(object? sender, EventArgs e)
        {
            Book? selected = BibleTreeView.SelectedBook;
            if (selected != null)
            {
                StatusBookLabel.Text = selected.Name;
            }
            else
            {
                StatusBookLabel.Text = string.Empty;
            }

        }

        /// <summary>
        /// Handles the event when the user selects a different chapter.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void HandleChapterSelected(object? sender, EventArgs e)
        {
            SetPreLoadState();
            Chapter? selected = BibleTreeView.SelectedChapter;
            if (selected != null)
            {
                StatusChapterLabel.Text = selected.Number.ToString();
                ChapterViewer.SetChapter(BibleTreeView.SelectedBook, selected);
            }
            else
            {
                StatusChapterLabel.Text = string.Empty;
                ChapterViewer.SetChapter(null, null);
            }
            SetPostLoadState();
            SetState();
        }
        private void HandleSaveRequested(object? sender, EventArgs e)
        {
            // Background save.
            _manager?.SaveDataAsync(_lastFileName, IO.IoMode.ClearText);
        }

        #endregion

        #region Private Methods / Functions
        /// <summary>
        /// Performs the process of adding the new transation and related placeholder records for
        /// books, chapters, and verses.
        /// </summary>
        /// <param name="newTranslation">
        /// The new <see cref="Translation"/> instance to create.
        /// </param>
        private async Task PerformCreateNewTranslationAsync(Translation newTranslation)
        {
            await Task.Yield();

            if (_manager != null)
                await _manager.AddNewTranslationAsync(newTranslation).ConfigureAwait(false);

            ContinueInMainThread(() =>
            {
                InitializeDataContent();
                SetPostLoadState();
                SetState();
            });
        }

        /// <summary>
        /// Performs the process of loading the content of the bible database.
        /// </summary>
        private async Task PerformDataLoadAsync(string fileName)
        {
            _manager?.Dispose();

            _manager = new BibleManager();
            await _manager.LoadDataAsync(fileName, IO.IoMode.ClearText).ConfigureAwait(false);

            ContinueInMainThread(() =>
            {
                InitializeDataContent();
                SetPostLoadState();
                SetState();
            });
        }

        /// <summary>
        /// Performs the process of saving the content of the bible database.
        /// </summary>
        private async Task PerformSaveOperationAsync()
        {
            if (_manager != null && _lastFileName != null)
            {
                await _manager.SaveDataAsync(_lastFileName, IO.IoMode.ClearText).ConfigureAwait(false);
            }

            ContinueInMainThread(() =>
            {
                SetPostLoadState();
                SetState();
            });
        }

        /// <summary>
        /// Peforms the process of creating a new database from an empty template.
        /// </summary>
        private async Task PeformCreateEmptyTemplateDbAsync()
        {
            if (_lastFileName != null)
            {
                _manager = new BibleManager();
                await _manager.CreateEmptyTemplateAsync().ConfigureAwait(false);
                await _manager.SaveDataAsync(_lastFileName, IO.IoMode.ClearText).ConfigureAwait(false);
            }

            ContinueInMainThread(() =>
            {
                SetPostLoadState();
                SetState();
            });
        }
        /// <summary>
        /// Sets the state of the UI controls before the data content is loaded.
        /// </summary>
        private void SetPreLoadStateWithDialog()
        {
            SetPreLoadState();
            _waitDialog = new WaitDialog();
            _waitDialog.Show();
            Application.DoEvents();
            SuspendLayout();
        }

        /// <summary>
        /// Creates and adds the most recently used file menu items.
        /// </summary>
        private void AddMruList()
        {
            foreach(ToolStripItem item in _mruMenuItems)
            {
                FileMenu.DropDownItems.Remove(item);
                item.Click -= HandleMruItemClicked;
                item.Dispose();
            }
            _mruMenuItems.Clear();

            if (_mruProvider != null && _mruProvider.EntryCount > 0)
            {
                int length = _mruProvider.EntryCount;
                if (length > 10)
                    length = 10;
                int index = 7;
                for(int count = 0; count < length; count++)
                {
                    MruFileEntry? entry = _mruProvider.GetEntry(count);
                    if (entry != null)
                    {
                        ToolStripMenuItem item = new ToolStripMenuItem
                        {
                            Text = entry.FileName,
                            Tag = entry.FileName
                        };
                        FileMenu.DropDownItems.Insert(index, item);
                        item.Click += HandleMruItemClicked;
                        _mruMenuItems.Add(item);
                        index++;
                    }
                }
                ToolStripSeparator mruDivider = new ToolStripSeparator
                {
                    Name="MruSeperator"
                };
                FileMenu.DropDownItems.Insert(index, mruDivider);
                _mruMenuItems.Add(mruDivider);
            }
        }
        #endregion
    }
}
