namespace Tbp.UI.Controls.Verses
{
    partial class EditVerseControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components;

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DisplayModeLabel = new Adaptive.Intelligence.Shared.UI.AdvancedLabel();
            EditPanel = new Panel();
            VerseEditText = new TextBox();
            EditTitleBar = new Adaptive.Intelligence.Shared.UI.GradientPanel();
            VerseDescLabel = new Adaptive.Intelligence.Shared.UI.AdvancedLabel();
            SaveChangesButton = new Button();
            RevertButton = new Button();
            CloseEditButton = new Button();
            ttp = new ToolTip(components);
            EditMenu = new ContextMenuStrip(components);
            EditMenuSave = new ToolStripMenuItem();
            EditMenuRevert = new ToolStripMenuItem();
            EditMenuCancel = new ToolStripMenuItem();
            ViewMenu = new ContextMenuStrip(components);
            ViewMenuEdit = new ToolStripMenuItem();
            VerseNumberLabel = new Adaptive.Intelligence.Shared.UI.AdvancedLabel();
            EditPanel.SuspendLayout();
            EditTitleBar.SuspendLayout();
            EditMenu.SuspendLayout();
            ViewMenu.SuspendLayout();
            SuspendLayout();
            // 
            // DisplayModeLabel
            // 
            DisplayModeLabel.Dock = DockStyle.Fill;
            DisplayModeLabel.Font = new Font("Cambria", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DisplayModeLabel.Location = new Point(30, 0);
            DisplayModeLabel.Name = "DisplayModeLabel";
            DisplayModeLabel.Size = new Size(769, 40);
            DisplayModeLabel.TabIndex = 0;
            DisplayModeLabel.TabStop = false;
            DisplayModeLabel.Text = "[Verse Text Here]";
            DisplayModeLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // EditPanel
            // 
            EditPanel.AutoScroll = true;
            EditPanel.Controls.Add(VerseEditText);
            EditPanel.Controls.Add(EditTitleBar);
            EditPanel.Dock = DockStyle.Fill;
            EditPanel.Location = new Point(30, 0);
            EditPanel.Name = "EditPanel";
            EditPanel.Size = new Size(769, 40);
            EditPanel.TabIndex = 2;
            EditPanel.Visible = false;
            // 
            // VerseEditText
            // 
            VerseEditText.AcceptsReturn = true;
            VerseEditText.AcceptsTab = true;
            VerseEditText.Dock = DockStyle.Fill;
            VerseEditText.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            VerseEditText.Location = new Point(0, 32);
            VerseEditText.Multiline = true;
            VerseEditText.Name = "VerseEditText";
            VerseEditText.Size = new Size(769, 8);
            VerseEditText.TabIndex = 3;
            ttp.SetToolTip(VerseEditText, "Edit the verse text here.");
            // 
            // EditTitleBar
            // 
            EditTitleBar.Controls.Add(VerseDescLabel);
            EditTitleBar.Controls.Add(SaveChangesButton);
            EditTitleBar.Controls.Add(RevertButton);
            EditTitleBar.Controls.Add(CloseEditButton);
            EditTitleBar.Dock = DockStyle.Top;
            EditTitleBar.Location = new Point(0, 0);
            EditTitleBar.Name = "EditTitleBar";
            EditTitleBar.Padding = new Padding(10, 0, 0, 0);
            EditTitleBar.Size = new Size(769, 32);
            EditTitleBar.TabIndex = 2;
            EditTitleBar.TemplateFile = "D:\\Adaptive.Intelligence\\Branding\\Adaptive Intelligence Button Template.template";
            // 
            // VerseDescLabel
            // 
            VerseDescLabel.BackColor = Color.Transparent;
            VerseDescLabel.Dock = DockStyle.Fill;
            VerseDescLabel.Font = new Font("Segoe UI", 9.75F);
            VerseDescLabel.ForeColor = Color.White;
            VerseDescLabel.Location = new Point(10, 0);
            VerseDescLabel.Name = "VerseDescLabel";
            VerseDescLabel.Size = new Size(663, 32);
            VerseDescLabel.TabIndex = 3;
            VerseDescLabel.TabStop = false;
            VerseDescLabel.Text = "(Book) (Chapter) (Verse)";
            VerseDescLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // SaveChangesButton
            // 
            SaveChangesButton.BackColor = Color.FromArgb(50, 255, 255, 255);
            SaveChangesButton.Dock = DockStyle.Right;
            SaveChangesButton.FlatStyle = FlatStyle.Flat;
            SaveChangesButton.ForeColor = Color.White;
            SaveChangesButton.Image = Properties.Resources.Save;
            SaveChangesButton.Location = new Point(673, 0);
            SaveChangesButton.Name = "SaveChangesButton";
            SaveChangesButton.Size = new Size(32, 32);
            SaveChangesButton.TabIndex = 2;
            ttp.SetToolTip(SaveChangesButton, "Save the current edits.");
            SaveChangesButton.UseVisualStyleBackColor = false;
            // 
            // RevertButton
            // 
            RevertButton.BackColor = Color.FromArgb(50, 255, 255, 255);
            RevertButton.Dock = DockStyle.Right;
            RevertButton.FlatStyle = FlatStyle.Flat;
            RevertButton.ForeColor = Color.White;
            RevertButton.Image = Properties.Resources._0000357_;
            RevertButton.Location = new Point(705, 0);
            RevertButton.Name = "RevertButton";
            RevertButton.Size = new Size(32, 32);
            RevertButton.TabIndex = 1;
            ttp.SetToolTip(RevertButton, "Cancel the edits and revert to the original version.");
            RevertButton.UseVisualStyleBackColor = false;
            // 
            // CloseEditButton
            // 
            CloseEditButton.BackColor = Color.FromArgb(50, 255, 255, 255);
            CloseEditButton.Dock = DockStyle.Right;
            CloseEditButton.FlatStyle = FlatStyle.Flat;
            CloseEditButton.ForeColor = Color.White;
            CloseEditButton.Image = Properties.Resources._0000216_;
            CloseEditButton.Location = new Point(737, 0);
            CloseEditButton.Name = "CloseEditButton";
            CloseEditButton.Size = new Size(32, 32);
            CloseEditButton.TabIndex = 0;
            ttp.SetToolTip(CloseEditButton, "Cancel the edits and close the editor.");
            CloseEditButton.UseVisualStyleBackColor = false;
            // 
            // EditMenu
            // 
            EditMenu.Items.AddRange(new ToolStripItem[] { EditMenuSave, EditMenuRevert, EditMenuCancel });
            EditMenu.Name = "EditMenu";
            EditMenu.Size = new Size(111, 70);
            // 
            // EditMenuSave
            // 
            EditMenuSave.Image = Properties.Resources.Save;
            EditMenuSave.Name = "EditMenuSave";
            EditMenuSave.Size = new Size(110, 22);
            EditMenuSave.Text = "&Save";
            EditMenuSave.ToolTipText = "Save the changes and close the editor.";
            // 
            // EditMenuRevert
            // 
            EditMenuRevert.Image = Properties.Resources._0000357_;
            EditMenuRevert.Name = "EditMenuRevert";
            EditMenuRevert.Size = new Size(110, 22);
            EditMenuRevert.Text = "&Revert";
            EditMenuRevert.ToolTipText = "Cancel the changes and revert to the original text.";
            // 
            // EditMenuCancel
            // 
            EditMenuCancel.Image = Properties.Resources._0000216_;
            EditMenuCancel.Name = "EditMenuCancel";
            EditMenuCancel.Size = new Size(110, 22);
            EditMenuCancel.Text = "&Cancel";
            EditMenuCancel.ToolTipText = "Cancel the changes and close the editor.";
            // 
            // ViewMenu
            // 
            ViewMenu.Items.AddRange(new ToolStripItem[] { ViewMenuEdit });
            ViewMenu.Name = "contextMenuStrip2";
            ViewMenu.Size = new Size(125, 26);
            // 
            // ViewMenuEdit
            // 
            ViewMenuEdit.Image = Properties.Resources._0001048_;
            ViewMenuEdit.Name = "ViewMenuEdit";
            ViewMenuEdit.Size = new Size(124, 22);
            ViewMenuEdit.Text = "&Edit Verse";
            ViewMenuEdit.ToolTipText = "Edit the text of this verse.";
            // 
            // VerseNumberLabel
            // 
            VerseNumberLabel.Dock = DockStyle.Left;
            VerseNumberLabel.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            VerseNumberLabel.Location = new Point(0, 0);
            VerseNumberLabel.Name = "VerseNumberLabel";
            VerseNumberLabel.Size = new Size(30, 40);
            VerseNumberLabel.TabIndex = 3;
            VerseNumberLabel.TabStop = false;
            VerseNumberLabel.Text = "XX";
            VerseNumberLabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // EditVerseControl
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(EditPanel);
            Controls.Add(DisplayModeLabel);
            Controls.Add(VerseNumberLabel);
            Name = "EditVerseControl";
            Size = new Size(799, 40);
            EditPanel.ResumeLayout(false);
            EditPanel.PerformLayout();
            EditTitleBar.ResumeLayout(false);
            EditMenu.ResumeLayout(false);
            ViewMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Adaptive.Intelligence.Shared.UI.AdvancedLabel DisplayModeLabel;
        private Panel EditPanel;
        private Adaptive.Intelligence.Shared.UI.GradientPanel EditTitleBar;
        private Button SaveChangesButton;
        private Button RevertButton;
        private Button CloseEditButton;
        private TextBox VerseEditText;
        private Adaptive.Intelligence.Shared.UI.AdvancedLabel VerseDescLabel;
        private ToolTip ttp;
        private ContextMenuStrip EditMenu;
        private ContextMenuStrip ViewMenu;
        private ToolStripMenuItem EditMenuSave;
        private ToolStripMenuItem EditMenuRevert;
        private ToolStripMenuItem EditMenuCancel;
        private ToolStripMenuItem ViewMenuEdit;
        private Adaptive.Intelligence.Shared.UI.AdvancedLabel VerseNumberLabel;
    }
}
