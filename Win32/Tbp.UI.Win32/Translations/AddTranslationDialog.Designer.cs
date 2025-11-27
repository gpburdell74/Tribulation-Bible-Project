namespace Tbp.UI.Win32.Translations
{
    partial class AddTranslationDialog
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
            SaveCancelBar = new Tbp.UI.Controls.Toolbars.SaveCancelToolbar();
            DialogHeader = new Adaptive.Intelligence.Shared.UI.DialogHeaderControl();
            NameLabel = new Adaptive.Intelligence.Shared.UI.AdvancedLabel();
            DescriptionLabel = new Adaptive.Intelligence.Shared.UI.AdvancedLabel();
            AuthorLabel = new Adaptive.Intelligence.Shared.UI.AdvancedLabel();
            SourceLabel = new Adaptive.Intelligence.Shared.UI.AdvancedLabel();
            AbbreviationLabel = new Adaptive.Intelligence.Shared.UI.AdvancedLabel();
            NameText = new TextBox();
            DescriptionText = new TextBox();
            AuthorText = new TextBox();
            SourceText = new TextBox();
            AbbreviationText = new TextBox();
            SuspendLayout();
            // 
            // SaveCancelBar
            // 
            SaveCancelBar.CancelButtonEnabled = true;
            SaveCancelBar.CancelButtonText = "Save";
            SaveCancelBar.CancelButtonVisible = true;
            SaveCancelBar.Dock = DockStyle.Bottom;
            SaveCancelBar.Font = new Font("Segoe UI", 9.75F);
            SaveCancelBar.Location = new Point(0, 221);
            SaveCancelBar.Name = "SaveCancelBar";
            SaveCancelBar.Padding = new Padding(5, 0, 5, 5);
            SaveCancelBar.SaveButtonEnabled = true;
            SaveCancelBar.SaveButtonText = "Save";
            SaveCancelBar.SaveButtonVisible = true;
            SaveCancelBar.Size = new Size(452, 40);
            SaveCancelBar.TabIndex = 11;
            // 
            // DialogHeader
            // 
            DialogHeader.BackColor = Color.White;
            DialogHeader.Caption = "Create New Translation";
            DialogHeader.DisplayImage = Properties.Resources.Translation;
            DialogHeader.Dock = DockStyle.Top;
            DialogHeader.ForeColor = Color.Black;
            DialogHeader.Instructions = "Enter the information below and Save to create a new translation and blank entries for each Book, Chapter and Verse in the text.";
            DialogHeader.Location = new Point(0, 0);
            DialogHeader.Name = "DialogHeader";
            DialogHeader.Size = new Size(452, 64);
            DialogHeader.TabIndex = 0;
            // 
            // NameLabel
            // 
            NameLabel.Font = new Font("Segoe UI", 9.75F);
            NameLabel.Location = new Point(0, 70);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(140, 25);
            NameLabel.TabIndex = 1;
            NameLabel.TabStop = false;
            NameLabel.Text = "&Name:";
            NameLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // DescriptionLabel
            // 
            DescriptionLabel.Font = new Font("Segoe UI", 9.75F);
            DescriptionLabel.Location = new Point(0, 130);
            DescriptionLabel.Name = "DescriptionLabel";
            DescriptionLabel.Size = new Size(140, 25);
            DescriptionLabel.TabIndex = 5;
            DescriptionLabel.TabStop = false;
            DescriptionLabel.Text = "&Description:";
            DescriptionLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // AuthorLabel
            // 
            AuthorLabel.Font = new Font("Segoe UI", 9.75F);
            AuthorLabel.Location = new Point(0, 160);
            AuthorLabel.Name = "AuthorLabel";
            AuthorLabel.Size = new Size(140, 25);
            AuthorLabel.TabIndex = 7;
            AuthorLabel.TabStop = false;
            AuthorLabel.Text = "Primary &Author:";
            AuthorLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // SourceLabel
            // 
            SourceLabel.Font = new Font("Segoe UI", 9.75F);
            SourceLabel.Location = new Point(0, 190);
            SourceLabel.Name = "SourceLabel";
            SourceLabel.Size = new Size(140, 25);
            SourceLabel.TabIndex = 9;
            SourceLabel.TabStop = false;
            SourceLabel.Text = "&Source:";
            SourceLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // AbbreviationLabel
            // 
            AbbreviationLabel.Font = new Font("Segoe UI", 9.75F);
            AbbreviationLabel.Location = new Point(0, 100);
            AbbreviationLabel.Name = "AbbreviationLabel";
            AbbreviationLabel.Size = new Size(140, 25);
            AbbreviationLabel.TabIndex = 3;
            AbbreviationLabel.TabStop = false;
            AbbreviationLabel.Text = "A&bbreviation:";
            AbbreviationLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // NameText
            // 
            NameText.Location = new Point(145, 70);
            NameText.Name = "NameText";
            NameText.Size = new Size(300, 25);
            NameText.TabIndex = 2;
            // 
            // DescriptionText
            // 
            DescriptionText.Location = new Point(145, 130);
            DescriptionText.Name = "DescriptionText";
            DescriptionText.Size = new Size(300, 25);
            DescriptionText.TabIndex = 6;
            // 
            // AuthorText
            // 
            AuthorText.Location = new Point(145, 160);
            AuthorText.Name = "AuthorText";
            AuthorText.Size = new Size(300, 25);
            AuthorText.TabIndex = 8;
            // 
            // SourceText
            // 
            SourceText.Location = new Point(145, 190);
            SourceText.Name = "SourceText";
            SourceText.Size = new Size(300, 25);
            SourceText.TabIndex = 10;
            // 
            // AbbreviationText
            // 
            AbbreviationText.Location = new Point(145, 100);
            AbbreviationText.Name = "AbbreviationText";
            AbbreviationText.Size = new Size(300, 25);
            AbbreviationText.TabIndex = 4;
            // 
            // AddTranslationDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(452, 261);
            ControlBox = false;
            Controls.Add(AbbreviationText);
            Controls.Add(SourceText);
            Controls.Add(AuthorText);
            Controls.Add(DescriptionText);
            Controls.Add(NameText);
            Controls.Add(AbbreviationLabel);
            Controls.Add(SourceLabel);
            Controls.Add(AuthorLabel);
            Controls.Add(DescriptionLabel);
            Controls.Add(NameLabel);
            Controls.Add(DialogHeader);
            Controls.Add(SaveCancelBar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddTranslationDialog";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add New Translation";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Controls.Toolbars.SaveCancelToolbar SaveCancelBar;
        private Adaptive.Intelligence.Shared.UI.DialogHeaderControl DialogHeader;
        private Adaptive.Intelligence.Shared.UI.AdvancedLabel NameLabel;
        private Adaptive.Intelligence.Shared.UI.AdvancedLabel DescriptionLabel;
        private Adaptive.Intelligence.Shared.UI.AdvancedLabel AuthorLabel;
        private Adaptive.Intelligence.Shared.UI.AdvancedLabel SourceLabel;
        private Adaptive.Intelligence.Shared.UI.AdvancedLabel AbbreviationLabel;
        private TextBox NameText;
        private TextBox DescriptionText;
        private TextBox AuthorText;
        private TextBox SourceText;
        private TextBox AbbreviationText;
    }
}