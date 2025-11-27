namespace Tbp.UI.Win32.Chapters
{
    partial class EditChapterDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DialogHeader = new Adaptive.Intelligence.Shared.UI.DialogHeaderControl();
            VersePanel = new Panel();
            VerseList = new ListBox();
            VerseTitleBar = new Adaptive.Intelligence.Shared.UI.AdvancedLabel();
            EditPanel = new Panel();
            ChapterLabel = new Adaptive.Intelligence.Shared.UI.AdvancedLabel();
            VersePanel.SuspendLayout();
            EditPanel.SuspendLayout();
            SuspendLayout();
            // 
            // DialogHeader
            // 
            DialogHeader.BackColor = Color.White;
            DialogHeader.Caption = "Edit The Chapter";
            DialogHeader.DisplayImage = Properties.Resources._0001373_;
            DialogHeader.Dock = DockStyle.Top;
            DialogHeader.ForeColor = Color.Black;
            DialogHeader.Instructions = "Select and edit or enter the text for the verses in this chapter below.";
            DialogHeader.Location = new Point(0, 0);
            DialogHeader.Name = "DialogHeader";
            DialogHeader.Size = new Size(1008, 64);
            DialogHeader.TabIndex = 0;
            // 
            // VersePanel
            // 
            VersePanel.Controls.Add(VerseList);
            VersePanel.Controls.Add(VerseTitleBar);
            VersePanel.Dock = DockStyle.Left;
            VersePanel.Location = new Point(0, 64);
            VersePanel.Name = "VersePanel";
            VersePanel.Size = new Size(128, 577);
            VersePanel.TabIndex = 1;
            // 
            // VerseList
            // 
            VerseList.Dock = DockStyle.Fill;
            VerseList.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            VerseList.FormattingEnabled = true;
            VerseList.Location = new Point(0, 17);
            VerseList.Name = "VerseList";
            VerseList.Size = new Size(128, 560);
            VerseList.TabIndex = 1;
            // 
            // VerseTitleBar
            // 
            VerseTitleBar.BackColor = SystemColors.ActiveCaption;
            VerseTitleBar.Dock = DockStyle.Top;
            VerseTitleBar.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            VerseTitleBar.ForeColor = SystemColors.ActiveCaptionText;
            VerseTitleBar.Location = new Point(0, 0);
            VerseTitleBar.Name = "VerseTitleBar";
            VerseTitleBar.Size = new Size(128, 17);
            VerseTitleBar.TabIndex = 0;
            VerseTitleBar.TabStop = false;
            VerseTitleBar.Text = "Verses";
            VerseTitleBar.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // EditPanel
            // 
            EditPanel.AutoScroll = true;
            EditPanel.Controls.Add(ChapterLabel);
            EditPanel.Dock = DockStyle.Fill;
            EditPanel.Location = new Point(128, 64);
            EditPanel.Name = "EditPanel";
            EditPanel.Size = new Size(880, 577);
            EditPanel.TabIndex = 2;
            // 
            // ChapterLabel
            // 
            ChapterLabel.Dock = DockStyle.Top;
            ChapterLabel.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ChapterLabel.Location = new Point(0, 0);
            ChapterLabel.Name = "ChapterLabel";
            ChapterLabel.Size = new Size(880, 33);
            ChapterLabel.TabIndex = 0;
            ChapterLabel.TabStop = false;
            ChapterLabel.Text = "[Chapter X]";
            ChapterLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // EditChapterDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1008, 641);
            Controls.Add(EditPanel);
            Controls.Add(VersePanel);
            Controls.Add(DialogHeader);
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EditChapterDialog";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Edit Chapter";
            VersePanel.ResumeLayout(false);
            EditPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Adaptive.Intelligence.Shared.UI.DialogHeaderControl DialogHeader;
        private Panel VersePanel;
        private ListBox VerseList;
        private Adaptive.Intelligence.Shared.UI.AdvancedLabel VerseTitleBar;
        private Panel EditPanel;
        private Adaptive.Intelligence.Shared.UI.AdvancedLabel ChapterLabel;
    }
}