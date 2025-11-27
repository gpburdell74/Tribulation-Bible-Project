namespace Tbp.UI.Win32
{
    partial class WaitDialog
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
            BackgroundPanel = new Adaptive.Intelligence.Shared.UI.GradientPanel();
            PleaseWaitLabel = new Adaptive.Intelligence.Shared.UI.AdvancedLabel();
            BackgroundPanel.SuspendLayout();
            SuspendLayout();
            // 
            // BackgroundPanel
            // 
            BackgroundPanel.BorderStyle = BorderStyle.FixedSingle;
            BackgroundPanel.Controls.Add(PleaseWaitLabel);
            BackgroundPanel.Dock = DockStyle.Fill;
            BackgroundPanel.Location = new Point(0, 0);
            BackgroundPanel.Name = "BackgroundPanel";
            BackgroundPanel.Padding = new Padding(10);
            BackgroundPanel.Size = new Size(294, 84);
            BackgroundPanel.TabIndex = 0;
            BackgroundPanel.TemplateFile = "D:\\Adaptive.Intelligence\\Branding\\Adaptive Intelligence Button Template.template";
            // 
            // PleaseWaitLabel
            // 
            PleaseWaitLabel.BackColor = Color.Transparent;
            PleaseWaitLabel.Dock = DockStyle.Fill;
            PleaseWaitLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PleaseWaitLabel.ForeColor = Color.White;
            PleaseWaitLabel.Location = new Point(10, 10);
            PleaseWaitLabel.Name = "PleaseWaitLabel";
            PleaseWaitLabel.Shadow = true;
            PleaseWaitLabel.Size = new Size(272, 62);
            PleaseWaitLabel.TabIndex = 0;
            PleaseWaitLabel.TabStop = false;
            PleaseWaitLabel.Text = "Please Wait...";
            PleaseWaitLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // WaitDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(294, 84);
            ControlBox = false;
            Controls.Add(BackgroundPanel);
            FormBorderStyle = FormBorderStyle.None;
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "WaitDialog";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackgroundPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Adaptive.Intelligence.Shared.UI.GradientPanel BackgroundPanel;
        private Adaptive.Intelligence.Shared.UI.AdvancedLabel PleaseWaitLabel;
    }
}