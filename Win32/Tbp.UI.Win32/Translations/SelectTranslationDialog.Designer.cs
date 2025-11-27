namespace Tbp.UI.Win32.Translations
{
    partial class SelectTranslationDialog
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
            TranslationList = new Adaptive.Intelligence.Shared.UI.ColumnSortListView();
            NameCol = new ColumnHeader();
            AbbrevCol = new ColumnHeader();
            DescCol = new ColumnHeader();
            ContainerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // DialogHeader
            // 
            DialogHeader.BackColor = Color.White;
            DialogHeader.Caption = "Select Translation";
            DialogHeader.DisplayImage = Properties.Resources._0004908_;
            DialogHeader.Dock = DockStyle.Top;
            DialogHeader.ForeColor = Color.Black;
            DialogHeader.Instructions = "Select the translation from the list below.";
            DialogHeader.Location = new Point(0, 0);
            DialogHeader.Name = "DialogHeader";
            DialogHeader.Size = new Size(484, 64);
            DialogHeader.TabIndex = 0;
            // 
            // SaveCancelBar
            // 
            SaveCancelBar.CancelButtonEnabled = false;
            SaveCancelBar.CancelButtonText = "Select";
            SaveCancelBar.CancelButtonVisible = true;
            SaveCancelBar.Dock = DockStyle.Bottom;
            SaveCancelBar.Font = new Font("Segoe UI", 9.75F);
            SaveCancelBar.Location = new Point(0, 316);
            SaveCancelBar.Name = "SaveCancelBar";
            SaveCancelBar.Padding = new Padding(0, 0, 5, 5);
            SaveCancelBar.SaveButtonEnabled = false;
            SaveCancelBar.SaveButtonText = "Select";
            SaveCancelBar.SaveButtonVisible = true;
            SaveCancelBar.Size = new Size(484, 45);
            SaveCancelBar.TabIndex = 2;
            // 
            // ContainerPanel
            // 
            ContainerPanel.Controls.Add(TranslationList);
            ContainerPanel.Dock = DockStyle.Fill;
            ContainerPanel.Location = new Point(0, 64);
            ContainerPanel.Name = "ContainerPanel";
            ContainerPanel.Padding = new Padding(20);
            ContainerPanel.Size = new Size(484, 252);
            ContainerPanel.TabIndex = 1;
            ContainerPanel.TemplateFile = "D:\\Adaptive.Intelligence\\Branding\\AI Light OK Template.template";
            // 
            // TranslationList
            // 
            TranslationList.Columns.AddRange(new ColumnHeader[] { NameCol, AbbrevCol, DescCol });
            TranslationList.Dock = DockStyle.Fill;
            TranslationList.FullRowSelect = true;
            TranslationList.GridLines = true;
            TranslationList.Location = new Point(20, 20);
            TranslationList.Name = "TranslationList";
            TranslationList.Size = new Size(444, 212);
            TranslationList.TabIndex = 3;
            TranslationList.UseCompatibleStateImageBehavior = false;
            TranslationList.View = View.Details;
            // 
            // NameCol
            // 
            NameCol.Text = "Name";
            NameCol.Width = 180;
            // 
            // AbbrevCol
            // 
            AbbrevCol.Text = "Abbreviation";
            AbbrevCol.Width = 120;
            // 
            // DescCol
            // 
            DescCol.Text = "Description";
            DescCol.Width = 120;
            // 
            // SelectTranslationDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 361);
            ControlBox = false;
            Controls.Add(ContainerPanel);
            Controls.Add(SaveCancelBar);
            Controls.Add(DialogHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SelectTranslationDialog";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Select Translation";
            ContainerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Adaptive.Intelligence.Shared.UI.DialogHeaderControl DialogHeader;
        private Controls.Toolbars.SaveCancelToolbar SaveCancelBar;
        private Adaptive.Intelligence.Shared.UI.GradientPanel ContainerPanel;
        private Adaptive.Intelligence.Shared.UI.ColumnSortListView TranslationList;
        private ColumnHeader NameCol;
        private ColumnHeader DescCol;
        private ColumnHeader AbbrevCol;
    }
}