using Adaptive.Intelligence.Shared.UI;

namespace Tbp.UI.Controls.Toolbars
{
    partial class SaveCancelToolbar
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
            TopLine = new LineControl();
            ButtonsPanel = new Panel();
            SaveButton = new TemplatedButton();
            ButtonDividerPanel = new Panel();
            CancelButton = new TemplatedButton();
            ButtonsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // TopLine
            // 
            TopLine.BevelBottomColor = SystemColors.ControlLight;
            TopLine.BevelTopColor = SystemColors.ControlDark;
            TopLine.Direction = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            TopLine.Dock = DockStyle.Top;
            TopLine.EndColor = Color.Lime;
            TopLine.LineWidth = 2;
            TopLine.Location = new Point(0, 0);
            TopLine.Mode = LineControlMode.Line;
            TopLine.Name = "TopLine";
            TopLine.Orientation = LineControlOrientation.Horizontal;
            TopLine.Size = new Size(1252, 2);
            TopLine.StartColor = Color.Blue;
            TopLine.TabIndex = 0;
            // 
            // ButtonsPanel
            // 
            ButtonsPanel.Controls.Add(SaveButton);
            ButtonsPanel.Controls.Add(ButtonDividerPanel);
            ButtonsPanel.Controls.Add(CancelButton);
            ButtonsPanel.Dock = DockStyle.Right;
            ButtonsPanel.Location = new Point(1016, 2);
            ButtonsPanel.Name = "ButtonsPanel";
            ButtonsPanel.Padding = new Padding(0, 4, 0, 0);
            ButtonsPanel.Size = new Size(236, 38);
            ButtonsPanel.TabIndex = 1;
            // 
            // SaveButton
            // 
            SaveButton.Checked = false;
            SaveButton.Dock = DockStyle.Right;
            SaveButton.Location = new Point(31, 4);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(100, 34);
            SaveButton.TabIndex = 1;
            SaveButton.TemplateFile = "D:\\Adaptive.Intelligence\\Tribulation Bible Project\\Win32\\Resources\\SaveButtonTemplate.template";
            SaveButton.Text = "Save";
            SaveButton.UseVisualStyleBackColor = true;
            // 
            // ButtonDividerPanel
            // 
            ButtonDividerPanel.Dock = DockStyle.Right;
            ButtonDividerPanel.Location = new Point(131, 4);
            ButtonDividerPanel.Name = "ButtonDividerPanel";
            ButtonDividerPanel.Size = new Size(5, 34);
            ButtonDividerPanel.TabIndex = 2;
            // 
            // CancelButton
            // 
            CancelButton.Checked = false;
            CancelButton.Dock = DockStyle.Right;
            CancelButton.Location = new Point(136, 4);
            CancelButton.Name = "CancelButton";
            CancelButton.Size = new Size(100, 34);
            CancelButton.TabIndex = 0;
            CancelButton.TemplateFile = "D:\\Adaptive.Intelligence\\Tribulation Bible Project\\Win32\\Resources\\CancelButtonTemplate.template";
            CancelButton.Text = "Cancel";
            CancelButton.UseVisualStyleBackColor = true;
            // 
            // SaveCancelToolbar
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Controls.Add(ButtonsPanel);
            Controls.Add(TopLine);
            Margin = new Padding(3);
            Name = "SaveCancelToolbar";
            Padding = new Padding(0, 0, 5, 5);
            Size = new Size(1257, 45);
            ButtonsPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private LineControl TopLine;
        private Panel ButtonsPanel;
        private TemplatedButton SaveButton;
        private TemplatedButton CancelButton;
        private Panel ButtonDividerPanel;
    }
}
