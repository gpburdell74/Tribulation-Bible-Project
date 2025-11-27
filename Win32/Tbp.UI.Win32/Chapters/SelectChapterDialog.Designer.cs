using Adaptive.Intelligence.Shared.UI;
using Tbp.UI.Controls.Toolbars;

namespace Tbp.UI.Win32.Chapters
{
    partial class SelectChapterDialog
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
            DialogHeader = new DialogHeaderControl();
            SaveCancelBar = new SaveCancelToolbar();
            ContainerPanel = new GradientPanel();
            ChapterList = new ListView();
            NameCol = new ColumnHeader();
            ContainerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // DialogHeader
            // 
            DialogHeader.BackColor = Color.White;
            DialogHeader.Caption = "Select Chapter";
            DialogHeader.DisplayImage = null;
            DialogHeader.Dock = DockStyle.Top;
            DialogHeader.ForeColor = Color.Black;
            DialogHeader.Instructions = "Select a chapter from the list below:";
            DialogHeader.Location = new Point(0, 0);
            DialogHeader.Name = "DialogHeader";
            DialogHeader.Size = new Size(384, 64);
            DialogHeader.TabIndex = 0;
            // 
            // SaveCancelBar
            // 
            SaveCancelBar.CancelButtonEnabled = true;
            SaveCancelBar.CancelButtonText = "Select";
            SaveCancelBar.CancelButtonVisible = true;
            SaveCancelBar.Dock = DockStyle.Bottom;
            SaveCancelBar.Font = new Font("Segoe UI", 9.75F);
            SaveCancelBar.Location = new Point(0, 416);
            SaveCancelBar.Name = "SaveCancelBar";
            SaveCancelBar.Padding = new Padding(0, 0, 5, 5);
            SaveCancelBar.SaveButtonEnabled = true;
            SaveCancelBar.SaveButtonText = "Select";
            SaveCancelBar.SaveButtonVisible = true;
            SaveCancelBar.Size = new Size(384, 45);
            SaveCancelBar.TabIndex = 1;
            // 
            // ContainerPanel
            // 
            ContainerPanel.Controls.Add(ChapterList);
            ContainerPanel.Dock = DockStyle.Fill;
            ContainerPanel.Location = new Point(0, 64);
            ContainerPanel.Name = "ContainerPanel";
            ContainerPanel.Padding = new Padding(10);
            ContainerPanel.Size = new Size(384, 352);
            ContainerPanel.TabIndex = 2;
            ContainerPanel.TemplateFile = "D:\\Adaptive.Intelligence\\Branding\\AI Light Save Template.template";
            // 
            // ChapterList
            // 
            ChapterList.Columns.AddRange(new ColumnHeader[] { NameCol });
            ChapterList.Dock = DockStyle.Fill;
            ChapterList.FullRowSelect = true;
            ChapterList.GridLines = true;
            ChapterList.Location = new Point(10, 10);
            ChapterList.Name = "ChapterList";
            ChapterList.Size = new Size(364, 332);
            ChapterList.TabIndex = 0;
            ChapterList.UseCompatibleStateImageBehavior = false;
            ChapterList.View = View.Details;
            // 
            // NameCol
            // 
            NameCol.Text = "Chapter";
            NameCol.Width = 350;
            // 
            // SelectChapterDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 461);
            ControlBox = false;
            Controls.Add(ContainerPanel);
            Controls.Add(SaveCancelBar);
            Controls.Add(DialogHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SelectChapterDialog";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Select Chapter";
            ContainerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DialogHeaderControl DialogHeader;
        private SaveCancelToolbar SaveCancelBar;
        private GradientPanel ContainerPanel;
        private ListView ChapterList;
        private ColumnHeader NameCol;

    }
}