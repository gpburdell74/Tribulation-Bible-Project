namespace Tbp.UI.Win32
{
    partial class SelectBookDialog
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
            BookList = new ListView();
            NameCol = new ColumnHeader();
            AuthorCol = new ColumnHeader();
            DescCol = new ColumnHeader();
            TestamentCol = new ColumnHeader();
            OrderCol = new ColumnHeader();
            ContainerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // DialogHeader
            // 
            DialogHeader.BackColor = Color.White;
            DialogHeader.Caption = "Select Book";
            DialogHeader.DisplayImage = null;
            DialogHeader.Dock = DockStyle.Top;
            DialogHeader.ForeColor = Color.Black;
            DialogHeader.Instructions = "Select a book from the list below:";
            DialogHeader.Location = new Point(0, 0);
            DialogHeader.Name = "DialogHeader";
            DialogHeader.Size = new Size(784, 64);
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
            SaveCancelBar.Size = new Size(784, 45);
            SaveCancelBar.TabIndex = 1;
            // 
            // ContainerPanel
            // 
            ContainerPanel.Controls.Add(BookList);
            ContainerPanel.Dock = DockStyle.Fill;
            ContainerPanel.Location = new Point(0, 64);
            ContainerPanel.Name = "ContainerPanel";
            ContainerPanel.Padding = new Padding(10);
            ContainerPanel.Size = new Size(784, 352);
            ContainerPanel.TabIndex = 2;
            ContainerPanel.TemplateFile = "D:\\Adaptive.Intelligence\\Branding\\AI Light Save Template.template";
            // 
            // BookList
            // 
            BookList.Columns.AddRange(new ColumnHeader[] { NameCol, AuthorCol, DescCol, TestamentCol, OrderCol });
            BookList.Dock = DockStyle.Fill;
            BookList.FullRowSelect = true;
            BookList.GridLines = true;
            BookList.Location = new Point(10, 10);
            BookList.Name = "BookList";
            BookList.Size = new Size(764, 332);
            BookList.TabIndex = 0;
            BookList.UseCompatibleStateImageBehavior = false;
            BookList.View = View.Details;
            // 
            // NameCol
            // 
            NameCol.Text = "Name";
            NameCol.Width = 150;
            // 
            // AuthorCol
            // 
            AuthorCol.Text = "Author";
            AuthorCol.Width = 120;
            // 
            // DescCol
            // 
            DescCol.Text = "Desc";
            DescCol.Width = 300;
            // 
            // TestamentCol
            // 
            TestamentCol.Text = "Testament";
            TestamentCol.Width = 90;
            // 
            // OrderCol
            // 
            OrderCol.Text = "Order";
            OrderCol.TextAlign = HorizontalAlignment.Center;
            // 
            // SelectBookDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            ControlBox = false;
            Controls.Add(ContainerPanel);
            Controls.Add(SaveCancelBar);
            Controls.Add(DialogHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SelectBookDialog";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Select Book";
            ContainerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Adaptive.Intelligence.Shared.UI.DialogHeaderControl DialogHeader;
        private Controls.Toolbars.SaveCancelToolbar SaveCancelBar;
        private Adaptive.Intelligence.Shared.UI.GradientPanel ContainerPanel;
        private ListView BookList;
        private ColumnHeader NameCol;
        private ColumnHeader AuthorCol;
        private ColumnHeader DescCol;
        private ColumnHeader TestamentCol;
        private ColumnHeader OrderCol;
    }
}