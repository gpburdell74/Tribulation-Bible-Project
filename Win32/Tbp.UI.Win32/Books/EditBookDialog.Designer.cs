namespace Tbp.UI.Win32
{
    partial class EditBookDialog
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
            SaveCancelBar = new Tbp.UI.Controls.Toolbars.SaveCancelToolbar();
            ContainerPanel = new Adaptive.Intelligence.Shared.UI.GradientPanel();
            BookLine = new Adaptive.Intelligence.Shared.UI.LineControl();
            DescriptionText = new TextBox();
            AuthorText = new TextBox();
            AbbrevText = new TextBox();
            ChapterCountTitleLabel = new Adaptive.Intelligence.Shared.UI.AdvancedLabel();
            AbbrevLabel = new Adaptive.Intelligence.Shared.UI.AdvancedLabel();
            ChapterCountLabel = new Adaptive.Intelligence.Shared.UI.AdvancedLabel();
            advancedLabel4 = new Adaptive.Intelligence.Shared.UI.AdvancedLabel();
            advancedLabel3 = new Adaptive.Intelligence.Shared.UI.AdvancedLabel();
            OriginalNameLabel = new Adaptive.Intelligence.Shared.UI.AdvancedLabel();
            OriginalNameText = new TextBox();
            NameLabel = new Adaptive.Intelligence.Shared.UI.AdvancedLabel();
            ContainerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // DialogHeader
            // 
            DialogHeader.BackColor = Color.White;
            DialogHeader.Caption = "Edit Book Information";
            DialogHeader.DisplayImage = Properties.Resources.Books_1;
            DialogHeader.Dock = DockStyle.Top;
            DialogHeader.ForeColor = Color.Black;
            DialogHeader.Instructions = "Enter or modify the information about: {) below.";
            DialogHeader.Location = new Point(0, 0);
            DialogHeader.Name = "DialogHeader";
            DialogHeader.Size = new Size(519, 64);
            DialogHeader.TabIndex = 0;
            // 
            // SaveCancelBar
            // 
            SaveCancelBar.CancelButtonEnabled = true;
            SaveCancelBar.CancelButtonText = "Save";
            SaveCancelBar.CancelButtonVisible = true;
            SaveCancelBar.Dock = DockStyle.Bottom;
            SaveCancelBar.Font = new Font("Segoe UI", 9.75F);
            SaveCancelBar.Location = new Point(0, 376);
            SaveCancelBar.Name = "SaveCancelBar";
            SaveCancelBar.Padding = new Padding(0, 0, 5, 5);
            SaveCancelBar.SaveButtonEnabled = true;
            SaveCancelBar.SaveButtonText = "Save";
            SaveCancelBar.SaveButtonVisible = true;
            SaveCancelBar.Size = new Size(519, 45);
            SaveCancelBar.TabIndex = 2;
            // 
            // ContainerPanel
            // 
            ContainerPanel.Controls.Add(BookLine);
            ContainerPanel.Controls.Add(DescriptionText);
            ContainerPanel.Controls.Add(AuthorText);
            ContainerPanel.Controls.Add(AbbrevText);
            ContainerPanel.Controls.Add(ChapterCountTitleLabel);
            ContainerPanel.Controls.Add(AbbrevLabel);
            ContainerPanel.Controls.Add(ChapterCountLabel);
            ContainerPanel.Controls.Add(advancedLabel4);
            ContainerPanel.Controls.Add(advancedLabel3);
            ContainerPanel.Controls.Add(OriginalNameLabel);
            ContainerPanel.Controls.Add(OriginalNameText);
            ContainerPanel.Controls.Add(NameLabel);
            ContainerPanel.Dock = DockStyle.Fill;
            ContainerPanel.Location = new Point(0, 64);
            ContainerPanel.Name = "ContainerPanel";
            ContainerPanel.Padding = new Padding(10);
            ContainerPanel.Size = new Size(519, 312);
            ContainerPanel.TabIndex = 1;
            ContainerPanel.TemplateFile = "D:\\Adaptive.Intelligence\\Branding\\AI Light Save Template.template";
            // 
            // BookLine
            // 
            BookLine.BevelBottomColor = SystemColors.ControlLight;
            BookLine.BevelTopColor = SystemColors.ControlDark;
            BookLine.Direction = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            BookLine.EndColor = Color.Navy;
            BookLine.LineWidth = 1;
            BookLine.Location = new Point(10, 40);
            BookLine.Mode = Adaptive.Intelligence.Shared.UI.LineControlMode.Line;
            BookLine.Name = "BookLine";
            BookLine.Orientation = Adaptive.Intelligence.Shared.UI.LineControlOrientation.Horizontal;
            BookLine.Size = new Size(500, 1);
            BookLine.StartColor = Color.DarkGreen;
            BookLine.TabIndex = 11;
            // 
            // DescriptionText
            // 
            DescriptionText.Location = new Point(155, 171);
            DescriptionText.Multiline = true;
            DescriptionText.Name = "DescriptionText";
            DescriptionText.Size = new Size(350, 130);
            DescriptionText.TabIndex = 10;
            // 
            // AuthorText
            // 
            AuthorText.Location = new Point(155, 111);
            AuthorText.Name = "AuthorText";
            AuthorText.Size = new Size(350, 25);
            AuthorText.TabIndex = 6;
            // 
            // AbbrevText
            // 
            AbbrevText.Location = new Point(155, 81);
            AbbrevText.Name = "AbbrevText";
            AbbrevText.Size = new Size(350, 25);
            AbbrevText.TabIndex = 4;
            // 
            // ChapterCountTitleLabel
            // 
            ChapterCountTitleLabel.BackColor = Color.Transparent;
            ChapterCountTitleLabel.Font = new Font("Segoe UI", 9.75F);
            ChapterCountTitleLabel.Location = new Point(10, 140);
            ChapterCountTitleLabel.Name = "ChapterCountTitleLabel";
            ChapterCountTitleLabel.Size = new Size(140, 25);
            ChapterCountTitleLabel.TabIndex = 7;
            ChapterCountTitleLabel.TabStop = false;
            ChapterCountTitleLabel.Text = "Number of Chapters:";
            ChapterCountTitleLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // AbbrevLabel
            // 
            AbbrevLabel.BackColor = Color.Transparent;
            AbbrevLabel.Font = new Font("Segoe UI", 9.75F);
            AbbrevLabel.Location = new Point(10, 80);
            AbbrevLabel.Name = "AbbrevLabel";
            AbbrevLabel.Size = new Size(140, 25);
            AbbrevLabel.TabIndex = 3;
            AbbrevLabel.TabStop = false;
            AbbrevLabel.Text = "&Abbreviation:";
            AbbrevLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ChapterCountLabel
            // 
            ChapterCountLabel.BackColor = Color.Transparent;
            ChapterCountLabel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ChapterCountLabel.Location = new Point(155, 141);
            ChapterCountLabel.Name = "ChapterCountLabel";
            ChapterCountLabel.Size = new Size(350, 24);
            ChapterCountLabel.TabIndex = 8;
            ChapterCountLabel.TabStop = false;
            ChapterCountLabel.Text = "999";
            ChapterCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // advancedLabel4
            // 
            advancedLabel4.BackColor = Color.Transparent;
            advancedLabel4.Font = new Font("Segoe UI", 9.75F);
            advancedLabel4.Location = new Point(10, 170);
            advancedLabel4.Name = "advancedLabel4";
            advancedLabel4.Size = new Size(140, 25);
            advancedLabel4.TabIndex = 9;
            advancedLabel4.TabStop = false;
            advancedLabel4.Text = "&Description:";
            advancedLabel4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // advancedLabel3
            // 
            advancedLabel3.BackColor = Color.Transparent;
            advancedLabel3.Font = new Font("Segoe UI", 9.75F);
            advancedLabel3.Location = new Point(10, 110);
            advancedLabel3.Name = "advancedLabel3";
            advancedLabel3.Size = new Size(140, 25);
            advancedLabel3.TabIndex = 5;
            advancedLabel3.TabStop = false;
            advancedLabel3.Text = "A&uthor:";
            advancedLabel3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // OriginalNameLabel
            // 
            OriginalNameLabel.BackColor = Color.Transparent;
            OriginalNameLabel.Font = new Font("Segoe UI", 9.75F);
            OriginalNameLabel.Location = new Point(10, 50);
            OriginalNameLabel.Name = "OriginalNameLabel";
            OriginalNameLabel.Size = new Size(140, 25);
            OriginalNameLabel.TabIndex = 1;
            OriginalNameLabel.TabStop = false;
            OriginalNameLabel.Text = "&Original Name:";
            OriginalNameLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // OriginalNameText
            // 
            OriginalNameText.Location = new Point(155, 51);
            OriginalNameText.Name = "OriginalNameText";
            OriginalNameText.Size = new Size(350, 25);
            OriginalNameText.TabIndex = 2;
            // 
            // NameLabel
            // 
            NameLabel.BackColor = Color.Transparent;
            NameLabel.Font = new Font("Cambria", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            NameLabel.Location = new Point(10, 10);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(495, 24);
            NameLabel.TabIndex = 0;
            NameLabel.TabStop = false;
            NameLabel.Text = "Book of ";
            NameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // EditBookDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(519, 421);
            ControlBox = false;
            Controls.Add(ContainerPanel);
            Controls.Add(SaveCancelBar);
            Controls.Add(DialogHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EditBookDialog";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Edit Book Information";
            ContainerPanel.ResumeLayout(false);
            ContainerPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Adaptive.Intelligence.Shared.UI.DialogHeaderControl DialogHeader;
        private Controls.Toolbars.SaveCancelToolbar SaveCancelBar;
        private Adaptive.Intelligence.Shared.UI.GradientPanel ContainerPanel;
        private TextBox AbbrevText;
        private Adaptive.Intelligence.Shared.UI.AdvancedLabel ChapterCountTitleLabel;
        private Adaptive.Intelligence.Shared.UI.AdvancedLabel AbbrevLabel;
        private Adaptive.Intelligence.Shared.UI.AdvancedLabel ChapterCountLabel;
        private Adaptive.Intelligence.Shared.UI.AdvancedLabel advancedLabel4;
        private Adaptive.Intelligence.Shared.UI.AdvancedLabel advancedLabel3;
        private Adaptive.Intelligence.Shared.UI.AdvancedLabel OriginalNameLabel;
        private TextBox OriginalNameText;
        private Adaptive.Intelligence.Shared.UI.AdvancedLabel NameLabel;
        private TextBox DescriptionText;
        private TextBox AuthorText;
        private Adaptive.Intelligence.Shared.UI.LineControl BookLine;
    }
}