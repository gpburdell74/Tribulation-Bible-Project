using Tbp.UI.Controls;

namespace Tbp.UI.Win32
{
    partial class MainDialog
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components;

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainDialog));
            MainMenu = new MenuStrip();
            FileMenu = new ToolStripMenuItem();
            FileMenuNew = new ToolStripMenuItem();
            FileMenuOpen = new ToolStripMenuItem();
            FileMenuClose = new ToolStripMenuItem();
            FileMenuDividerA = new ToolStripSeparator();
            FileMenuSave = new ToolStripMenuItem();
            FileMenuSaveAs = new ToolStripMenuItem();
            FileMenuDividerB = new ToolStripSeparator();
            FileMenuExit = new ToolStripMenuItem();
            EditMenu = new ToolStripMenuItem();
            EditMenuTranslations = new ToolStripMenuItem();
            EditMenuTranslationsAddNew = new ToolStripMenuItem();
            EditMenuTranslationsEdit = new ToolStripMenuItem();
            EditMenuTranslationsDelete = new ToolStripMenuItem();
            EditMenuBooks = new ToolStripMenuItem();
            EditMenuChapters = new ToolStripMenuItem();
            EditMenuVerses = new ToolStripMenuItem();
            EditMenuDividerA = new ToolStripSeparator();
            EditMenuCommentaries = new ToolStripMenuItem();
            EditMenuIndexes = new ToolStripMenuItem();
            MainStatus = new StatusStrip();
            StatusTranslationLabel = new ToolStripStatusLabel();
            StatusTestamentLabel = new ToolStripStatusLabel();
            StatusBookLabel = new ToolStripStatusLabel();
            StatusChapterLabel = new ToolStripStatusLabel();
            ExplorerPanel = new Panel();
            BibleTreeView = new Tbp.UI.Controls.BibleTree.BibleTreeViewControl();
            TranslationPanel = new Adaptive.Intelligence.Shared.UI.GradientPanel();
            TranslationList = new TranslationsDropDown();
            SelectTranslationLabel = new Adaptive.Intelligence.Shared.UI.AdvancedLabel();
            ExplorerTitleBar = new Adaptive.Intelligence.Shared.UI.GradientPanel();
            ExplorerTitleLabel = new Label();
            ExplorerSplitter = new Splitter();
            MainToolbar = new ToolStrip();
            ToolbarNew = new ToolStripButton();
            ToolbarOpen = new ToolStripButton();
            ToolbarSave = new ToolStripButton();
            ToolbarEditDivider = new ToolStripSeparator();
            ToolbarEditTranslations = new ToolStripButton();
            ToolbarEditBooks = new ToolStripButton();
            ToolbarEditChapters = new ToolStripButton();
            ToolbarEditVerses = new ToolStripButton();
            ToolbarEditCommentaries = new ToolStripButton();
            ToolbarManageIndexes = new ToolStripButton();
            ContentPanel = new Panel();
            ChapterViewer = new Tbp.UI.Controls.ChapterViewer.ChapterViewerControl();
            ContentSplitter = new Splitter();
            ResultsPanel = new Panel();
            MainMenu.SuspendLayout();
            MainStatus.SuspendLayout();
            ExplorerPanel.SuspendLayout();
            TranslationPanel.SuspendLayout();
            ExplorerTitleBar.SuspendLayout();
            MainToolbar.SuspendLayout();
            ContentPanel.SuspendLayout();
            SuspendLayout();
            // 
            // MainMenu
            // 
            MainMenu.Items.AddRange(new ToolStripItem[] { FileMenu, EditMenu });
            MainMenu.Location = new Point(0, 0);
            MainMenu.Name = "MainMenu";
            MainMenu.Size = new Size(1361, 24);
            MainMenu.TabIndex = 0;
            MainMenu.Text = "menuStrip1";
            // 
            // FileMenu
            // 
            FileMenu.DropDownItems.AddRange(new ToolStripItem[] { FileMenuNew, FileMenuOpen, FileMenuClose, FileMenuDividerA, FileMenuSave, FileMenuSaveAs, FileMenuDividerB, FileMenuExit });
            FileMenu.Name = "FileMenu";
            FileMenu.Size = new Size(37, 20);
            FileMenu.Text = "&File";
            // 
            // FileMenuNew
            // 
            FileMenuNew.Image = Properties.Resources.BibleDB;
            FileMenuNew.Name = "FileMenuNew";
            FileMenuNew.ShortcutKeys = Keys.Control | Keys.N;
            FileMenuNew.Size = new Size(165, 22);
            FileMenuNew.Text = "&New";
            // 
            // FileMenuOpen
            // 
            FileMenuOpen.Image = Properties.Resources.Open16;
            FileMenuOpen.Name = "FileMenuOpen";
            FileMenuOpen.ShortcutKeys = Keys.Control | Keys.O;
            FileMenuOpen.Size = new Size(165, 22);
            FileMenuOpen.Text = "&Open";
            // 
            // FileMenuClose
            // 
            FileMenuClose.Name = "FileMenuClose";
            FileMenuClose.Size = new Size(165, 22);
            FileMenuClose.Text = "C&lose";
            // 
            // FileMenuDividerA
            // 
            FileMenuDividerA.Name = "FileMenuDividerA";
            FileMenuDividerA.Size = new Size(162, 6);
            // 
            // FileMenuSave
            // 
            FileMenuSave.Image = Properties.Resources.Save16;
            FileMenuSave.Name = "FileMenuSave";
            FileMenuSave.ShortcutKeys = Keys.Control | Keys.S;
            FileMenuSave.Size = new Size(165, 22);
            FileMenuSave.Text = "&Save";
            // 
            // FileMenuSaveAs
            // 
            FileMenuSaveAs.Name = "FileMenuSaveAs";
            FileMenuSaveAs.ShortcutKeys = Keys.Control | Keys.A;
            FileMenuSaveAs.Size = new Size(165, 22);
            FileMenuSaveAs.Text = "Save &As...";
            // 
            // FileMenuDividerB
            // 
            FileMenuDividerB.Name = "FileMenuDividerB";
            FileMenuDividerB.Size = new Size(162, 6);
            // 
            // FileMenuExit
            // 
            FileMenuExit.Name = "FileMenuExit";
            FileMenuExit.ShortcutKeys = Keys.Alt | Keys.F4;
            FileMenuExit.Size = new Size(165, 22);
            FileMenuExit.Text = "E&xit";
            // 
            // EditMenu
            // 
            EditMenu.DropDownItems.AddRange(new ToolStripItem[] { EditMenuTranslations, EditMenuBooks, EditMenuChapters, EditMenuVerses, EditMenuDividerA, EditMenuCommentaries, EditMenuIndexes });
            EditMenu.Name = "EditMenu";
            EditMenu.Size = new Size(39, 20);
            EditMenu.Text = "&Edit";
            // 
            // EditMenuTranslations
            // 
            EditMenuTranslations.DropDownItems.AddRange(new ToolStripItem[] { EditMenuTranslationsAddNew, EditMenuTranslationsEdit, EditMenuTranslationsDelete });
            EditMenuTranslations.Name = "EditMenuTranslations";
            EditMenuTranslations.Size = new Size(180, 22);
            EditMenuTranslations.Text = "&Translations...";
            // 
            // EditMenuTranslationsAddNew
            // 
            EditMenuTranslationsAddNew.Image = Properties.Resources.Add16;
            EditMenuTranslationsAddNew.Name = "EditMenuTranslationsAddNew";
            EditMenuTranslationsAddNew.Size = new Size(132, 22);
            EditMenuTranslationsAddNew.Text = "&Add New...";
            // 
            // EditMenuTranslationsEdit
            // 
            EditMenuTranslationsEdit.Image = Properties.Resources.Edit16;
            EditMenuTranslationsEdit.Name = "EditMenuTranslationsEdit";
            EditMenuTranslationsEdit.Size = new Size(132, 22);
            EditMenuTranslationsEdit.Text = "&Edit...";
            // 
            // EditMenuTranslationsDelete
            // 
            EditMenuTranslationsDelete.Image = Properties.Resources.Delete16;
            EditMenuTranslationsDelete.Name = "EditMenuTranslationsDelete";
            EditMenuTranslationsDelete.Size = new Size(132, 22);
            EditMenuTranslationsDelete.Text = "&Delete...";
            // 
            // EditMenuBooks
            // 
            EditMenuBooks.Name = "EditMenuBooks";
            EditMenuBooks.Size = new Size(180, 22);
            EditMenuBooks.Text = "&Books...";
            // 
            // EditMenuChapters
            // 
            EditMenuChapters.Name = "EditMenuChapters";
            EditMenuChapters.Size = new Size(180, 22);
            EditMenuChapters.Text = "&Chapters...";
            // 
            // EditMenuVerses
            // 
            EditMenuVerses.Name = "EditMenuVerses";
            EditMenuVerses.Size = new Size(180, 22);
            EditMenuVerses.Text = "&Verses...";
            // 
            // EditMenuDividerA
            // 
            EditMenuDividerA.Name = "EditMenuDividerA";
            EditMenuDividerA.Size = new Size(177, 6);
            // 
            // EditMenuCommentaries
            // 
            EditMenuCommentaries.Name = "EditMenuCommentaries";
            EditMenuCommentaries.Size = new Size(180, 22);
            EditMenuCommentaries.Text = "Co&mmentaries...";
            // 
            // EditMenuIndexes
            // 
            EditMenuIndexes.Name = "EditMenuIndexes";
            EditMenuIndexes.Size = new Size(180, 22);
            EditMenuIndexes.Text = "&Indexes...";
            // 
            // MainStatus
            // 
            MainStatus.Items.AddRange(new ToolStripItem[] { StatusTranslationLabel, StatusTestamentLabel, StatusBookLabel, StatusChapterLabel });
            MainStatus.Location = new Point(0, 572);
            MainStatus.Name = "MainStatus";
            MainStatus.Size = new Size(1361, 22);
            MainStatus.TabIndex = 1;
            MainStatus.Text = "statusStrip1";
            // 
            // StatusTranslationLabel
            // 
            StatusTranslationLabel.Name = "StatusTranslationLabel";
            StatusTranslationLabel.Size = new Size(44, 17);
            StatusTranslationLabel.Text = "(None)";
            // 
            // StatusTestamentLabel
            // 
            StatusTestamentLabel.Name = "StatusTestamentLabel";
            StatusTestamentLabel.Size = new Size(0, 17);
            // 
            // StatusBookLabel
            // 
            StatusBookLabel.Name = "StatusBookLabel";
            StatusBookLabel.Size = new Size(0, 17);
            // 
            // StatusChapterLabel
            // 
            StatusChapterLabel.Name = "StatusChapterLabel";
            StatusChapterLabel.Size = new Size(0, 17);
            // 
            // ExplorerPanel
            // 
            ExplorerPanel.Controls.Add(BibleTreeView);
            ExplorerPanel.Controls.Add(TranslationPanel);
            ExplorerPanel.Controls.Add(ExplorerTitleBar);
            ExplorerPanel.Dock = DockStyle.Left;
            ExplorerPanel.Location = new Point(0, 49);
            ExplorerPanel.Name = "ExplorerPanel";
            ExplorerPanel.Size = new Size(300, 523);
            ExplorerPanel.TabIndex = 2;
            ExplorerPanel.Visible = false;
            // 
            // BibleTreeView
            // 
            BibleTreeView.Dock = DockStyle.Fill;
            BibleTreeView.Location = new Point(0, 76);
            BibleTreeView.Name = "BibleTreeView";
            BibleTreeView.Size = new Size(300, 447);
            BibleTreeView.TabIndex = 3;
            // 
            // TranslationPanel
            // 
            TranslationPanel.Controls.Add(TranslationList);
            TranslationPanel.Controls.Add(SelectTranslationLabel);
            TranslationPanel.Dock = DockStyle.Top;
            TranslationPanel.Location = new Point(0, 25);
            TranslationPanel.Name = "TranslationPanel";
            TranslationPanel.Padding = new Padding(5);
            TranslationPanel.Size = new Size(300, 51);
            TranslationPanel.TabIndex = 2;
            TranslationPanel.TemplateFile = "D:\\Adaptive.Intelligence\\Branding\\Light Panel Template.template";
            // 
            // TranslationList
            // 
            TranslationList.Dock = DockStyle.Top;
            TranslationList.FormattingEnabled = true;
            TranslationList.Location = new Point(5, 22);
            TranslationList.Name = "TranslationList";
            TranslationList.Size = new Size(290, 25);
            TranslationList.TabIndex = 1;
            // 
            // SelectTranslationLabel
            // 
            SelectTranslationLabel.BackColor = Color.Transparent;
            SelectTranslationLabel.Dock = DockStyle.Top;
            SelectTranslationLabel.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SelectTranslationLabel.Location = new Point(5, 5);
            SelectTranslationLabel.Name = "SelectTranslationLabel";
            SelectTranslationLabel.Padding = new Padding(0, 10, 0, 0);
            SelectTranslationLabel.Size = new Size(290, 17);
            SelectTranslationLabel.TabIndex = 0;
            SelectTranslationLabel.TabStop = false;
            SelectTranslationLabel.Text = "Select Translation:";
            SelectTranslationLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ExplorerTitleBar
            // 
            ExplorerTitleBar.Controls.Add(ExplorerTitleLabel);
            ExplorerTitleBar.Dock = DockStyle.Top;
            ExplorerTitleBar.Location = new Point(0, 0);
            ExplorerTitleBar.Name = "ExplorerTitleBar";
            ExplorerTitleBar.Size = new Size(300, 25);
            ExplorerTitleBar.TabIndex = 1;
            ExplorerTitleBar.TemplateFile = "D:\\Adaptive.Intelligence\\Branding\\Adaptive Intelligence Button Template.template";
            // 
            // ExplorerTitleLabel
            // 
            ExplorerTitleLabel.BackColor = Color.Transparent;
            ExplorerTitleLabel.Dock = DockStyle.Top;
            ExplorerTitleLabel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ExplorerTitleLabel.ForeColor = Color.White;
            ExplorerTitleLabel.Location = new Point(0, 0);
            ExplorerTitleLabel.Name = "ExplorerTitleLabel";
            ExplorerTitleLabel.Size = new Size(300, 17);
            ExplorerTitleLabel.TabIndex = 1;
            ExplorerTitleLabel.Text = "Bible Explorer";
            // 
            // ExplorerSplitter
            // 
            ExplorerSplitter.BackColor = SystemColors.ControlDarkDark;
            ExplorerSplitter.BorderStyle = BorderStyle.Fixed3D;
            ExplorerSplitter.Location = new Point(300, 49);
            ExplorerSplitter.Name = "ExplorerSplitter";
            ExplorerSplitter.Size = new Size(7, 523);
            ExplorerSplitter.TabIndex = 3;
            ExplorerSplitter.TabStop = false;
            ExplorerSplitter.Visible = false;
            // 
            // MainToolbar
            // 
            MainToolbar.Items.AddRange(new ToolStripItem[] { ToolbarNew, ToolbarOpen, ToolbarSave, ToolbarEditDivider, ToolbarEditTranslations, ToolbarEditBooks, ToolbarEditChapters, ToolbarEditVerses, ToolbarEditCommentaries, ToolbarManageIndexes });
            MainToolbar.Location = new Point(0, 24);
            MainToolbar.Name = "MainToolbar";
            MainToolbar.Size = new Size(1361, 25);
            MainToolbar.TabIndex = 4;
            MainToolbar.Text = "toolStrip1";
            // 
            // ToolbarNew
            // 
            ToolbarNew.DisplayStyle = ToolStripItemDisplayStyle.Image;
            ToolbarNew.Image = Properties.Resources.BibleDB;
            ToolbarNew.ImageTransparentColor = Color.Magenta;
            ToolbarNew.Name = "ToolbarNew";
            ToolbarNew.Size = new Size(23, 22);
            ToolbarNew.Text = "toolStripButton1";
            ToolbarNew.ToolTipText = "Create New Bible Database";
            // 
            // ToolbarOpen
            // 
            ToolbarOpen.DisplayStyle = ToolStripItemDisplayStyle.Image;
            ToolbarOpen.Image = Properties.Resources.Open16;
            ToolbarOpen.ImageTransparentColor = Color.Magenta;
            ToolbarOpen.Name = "ToolbarOpen";
            ToolbarOpen.Size = new Size(23, 22);
            ToolbarOpen.Text = "Open Bible Database";
            ToolbarOpen.ToolTipText = "Open Bible Database";
            // 
            // ToolbarSave
            // 
            ToolbarSave.DisplayStyle = ToolStripItemDisplayStyle.Image;
            ToolbarSave.Image = Properties.Resources.Save16;
            ToolbarSave.ImageTransparentColor = Color.Magenta;
            ToolbarSave.Name = "ToolbarSave";
            ToolbarSave.Size = new Size(23, 22);
            ToolbarSave.Text = "Save Database";
            // 
            // ToolbarEditDivider
            // 
            ToolbarEditDivider.Name = "ToolbarEditDivider";
            ToolbarEditDivider.Size = new Size(6, 25);
            // 
            // ToolbarEditTranslations
            // 
            ToolbarEditTranslations.DisplayStyle = ToolStripItemDisplayStyle.Image;
            ToolbarEditTranslations.Image = (Image)resources.GetObject("ToolbarEditTranslations.Image");
            ToolbarEditTranslations.ImageTransparentColor = Color.Magenta;
            ToolbarEditTranslations.Name = "ToolbarEditTranslations";
            ToolbarEditTranslations.Size = new Size(23, 22);
            ToolbarEditTranslations.Text = "Edit Translations";
            // 
            // ToolbarEditBooks
            // 
            ToolbarEditBooks.DisplayStyle = ToolStripItemDisplayStyle.Image;
            ToolbarEditBooks.Image = (Image)resources.GetObject("ToolbarEditBooks.Image");
            ToolbarEditBooks.ImageTransparentColor = Color.Magenta;
            ToolbarEditBooks.Name = "ToolbarEditBooks";
            ToolbarEditBooks.Size = new Size(23, 22);
            ToolbarEditBooks.Text = "Edit Books";
            // 
            // ToolbarEditChapters
            // 
            ToolbarEditChapters.DisplayStyle = ToolStripItemDisplayStyle.Image;
            ToolbarEditChapters.Image = (Image)resources.GetObject("ToolbarEditChapters.Image");
            ToolbarEditChapters.ImageTransparentColor = Color.Magenta;
            ToolbarEditChapters.Name = "ToolbarEditChapters";
            ToolbarEditChapters.Size = new Size(23, 22);
            ToolbarEditChapters.Text = "Edit Chapters";
            // 
            // ToolbarEditVerses
            // 
            ToolbarEditVerses.DisplayStyle = ToolStripItemDisplayStyle.Image;
            ToolbarEditVerses.Image = (Image)resources.GetObject("ToolbarEditVerses.Image");
            ToolbarEditVerses.ImageTransparentColor = Color.Magenta;
            ToolbarEditVerses.Name = "ToolbarEditVerses";
            ToolbarEditVerses.Size = new Size(23, 22);
            ToolbarEditVerses.Text = "Edit Verses";
            // 
            // ToolbarEditCommentaries
            // 
            ToolbarEditCommentaries.DisplayStyle = ToolStripItemDisplayStyle.Image;
            ToolbarEditCommentaries.Image = (Image)resources.GetObject("ToolbarEditCommentaries.Image");
            ToolbarEditCommentaries.ImageTransparentColor = Color.Magenta;
            ToolbarEditCommentaries.Name = "ToolbarEditCommentaries";
            ToolbarEditCommentaries.Size = new Size(23, 22);
            ToolbarEditCommentaries.Text = "Edit Commentaries";
            // 
            // ToolbarManageIndexes
            // 
            ToolbarManageIndexes.DisplayStyle = ToolStripItemDisplayStyle.Image;
            ToolbarManageIndexes.Image = (Image)resources.GetObject("ToolbarManageIndexes.Image");
            ToolbarManageIndexes.ImageTransparentColor = Color.Magenta;
            ToolbarManageIndexes.Name = "ToolbarManageIndexes";
            ToolbarManageIndexes.Size = new Size(23, 22);
            ToolbarManageIndexes.Text = "Manage Indexes";
            // 
            // ContentPanel
            // 
            ContentPanel.Controls.Add(ChapterViewer);
            ContentPanel.Dock = DockStyle.Top;
            ContentPanel.Location = new Point(307, 49);
            ContentPanel.Name = "ContentPanel";
            ContentPanel.Size = new Size(1054, 308);
            ContentPanel.TabIndex = 5;
            ContentPanel.Visible = false;
            // 
            // ChapterViewer
            // 
            ChapterViewer.Dock = DockStyle.Fill;
            ChapterViewer.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ChapterViewer.Location = new Point(0, 0);
            ChapterViewer.Margin = new Padding(48, 22, 48, 22);
            ChapterViewer.Name = "ChapterViewer";
            ChapterViewer.Size = new Size(1054, 308);
            ChapterViewer.TabIndex = 0;
            ChapterViewer.Visible = false;
            // 
            // ContentSplitter
            // 
            ContentSplitter.BackColor = SystemColors.ControlDarkDark;
            ContentSplitter.BorderStyle = BorderStyle.Fixed3D;
            ContentSplitter.Dock = DockStyle.Top;
            ContentSplitter.Location = new Point(307, 357);
            ContentSplitter.Name = "ContentSplitter";
            ContentSplitter.Size = new Size(1054, 7);
            ContentSplitter.TabIndex = 6;
            ContentSplitter.TabStop = false;
            ContentSplitter.Visible = false;
            // 
            // ResultsPanel
            // 
            ResultsPanel.Dock = DockStyle.Fill;
            ResultsPanel.Location = new Point(307, 364);
            ResultsPanel.Name = "ResultsPanel";
            ResultsPanel.Size = new Size(1054, 208);
            ResultsPanel.TabIndex = 7;
            ResultsPanel.Visible = false;
            // 
            // MainDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1361, 594);
            Controls.Add(ResultsPanel);
            Controls.Add(ContentSplitter);
            Controls.Add(ContentPanel);
            Controls.Add(ExplorerSplitter);
            Controls.Add(ExplorerPanel);
            Controls.Add(MainStatus);
            Controls.Add(MainToolbar);
            Controls.Add(MainMenu);
            KeyPreview = true;
            MainMenuStrip = MainMenu;
            Name = "MainDialog";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Secure Bible";
            MainMenu.ResumeLayout(false);
            MainMenu.PerformLayout();
            MainStatus.ResumeLayout(false);
            MainStatus.PerformLayout();
            ExplorerPanel.ResumeLayout(false);
            TranslationPanel.ResumeLayout(false);
            ExplorerTitleBar.ResumeLayout(false);
            MainToolbar.ResumeLayout(false);
            MainToolbar.PerformLayout();
            ContentPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip MainMenu;
        private ToolStripMenuItem FileMenu;
        private ToolStripMenuItem FileMenuNew;
        private ToolStripMenuItem FileMenuOpen;
        private ToolStripMenuItem FileMenuClose;
        private ToolStripSeparator FileMenuDividerA;
        private ToolStripMenuItem FileMenuSave;
        private ToolStripMenuItem FileMenuSaveAs;
        private ToolStripSeparator FileMenuDividerB;
        private ToolStripMenuItem FileMenuExit;
        private StatusStrip MainStatus;
        private Panel ExplorerPanel;
        private Splitter ExplorerSplitter;
        private ToolStrip MainToolbar;
        private Adaptive.Intelligence.Shared.UI.GradientPanel ExplorerTitleBar;
        private Label ExplorerTitleLabel;
        private Adaptive.Intelligence.Shared.UI.GradientPanel TranslationPanel;
        private TranslationsDropDown TranslationList;
        private Adaptive.Intelligence.Shared.UI.AdvancedLabel SelectTranslationLabel;
        private Controls.BibleTree.BibleTreeViewControl BibleTreeView;
        private Panel ContentPanel;
        private Splitter ContentSplitter;
        private Panel ResultsPanel;
        private ToolStripStatusLabel StatusTranslationLabel;
        private ToolStripStatusLabel StatusTestamentLabel;
        private ToolStripStatusLabel StatusBookLabel;
        private ToolStripStatusLabel StatusChapterLabel;
        private Controls.ChapterViewer.ChapterViewerControl ChapterViewer;
        private ToolStripMenuItem EditMenu;
        private ToolStripMenuItem EditMenuTranslations;
        private ToolStripMenuItem EditMenuBooks;
        private ToolStripMenuItem EditMenuChapters;
        private ToolStripMenuItem EditMenuVerses;
        private ToolStripSeparator EditMenuDividerA;
        private ToolStripMenuItem EditMenuCommentaries;
        private ToolStripMenuItem EditMenuIndexes;
        private ToolStripMenuItem EditMenuTranslationsAddNew;
        private ToolStripMenuItem EditMenuTranslationsEdit;
        private ToolStripMenuItem EditMenuTranslationsDelete;
        private ToolStripButton ToolbarNew;
        private ToolStripButton ToolbarOpen;
        private ToolStripButton ToolbarSave;
        private ToolStripSeparator ToolbarEditDivider;
        private ToolStripButton ToolbarEditTranslations;
        private ToolStripButton ToolbarEditBooks;
        private ToolStripButton ToolbarEditChapters;
        private ToolStripButton ToolbarEditVerses;
        private ToolStripButton ToolbarEditCommentaries;
        private ToolStripButton ToolbarManageIndexes;
    }
}
