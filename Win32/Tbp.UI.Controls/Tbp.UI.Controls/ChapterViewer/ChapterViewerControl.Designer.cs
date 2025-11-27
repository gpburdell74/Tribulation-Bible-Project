using Adaptive.Intelligence.Shared.UI;
using Tbp.UI.Controls.MarkupSnippetViewer;

namespace Tbp.UI.Controls.ChapterViewer
{
    partial class ChapterViewerControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components;

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChapterViewerControl));
            BookLabel = new AdvancedLabel();
            ChapterLabel = new AdvancedLabel();
            ControlPanel = new Panel();
            RightButton = new AIButton();
            LeftButton = new AIButton();
            ContentText = new MarkupSnippetViewerControl();
            FontPanel = new Panel();
            label1 = new Label();
            FontList = new ComboBox();
            SizeLabel = new Label();
            integerTextBox1 = new Adaptive.Intelligence.Shared.UI.IntegerTextBox();
            ControlPanel.SuspendLayout();
            FontPanel.SuspendLayout();
            SuspendLayout();

            // 
            // BookLabel
            // 
            BookLabel.Dock = DockStyle.Top;
            BookLabel.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BookLabel.Location = new Point(0, 0);
            BookLabel.Name = "BookLabel";
            BookLabel.Shadow = true;
            BookLabel.Size = new Size(992, 31);
            BookLabel.TabIndex = 0;
            BookLabel.TabStop = false;
            BookLabel.Text = "Genesis";
            BookLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ChapterLabel
            // 
            ChapterLabel.Dock = DockStyle.Top;
            ChapterLabel.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ChapterLabel.Location = new Point(0, 31);
            ChapterLabel.Name = "ChapterLabel";
            ChapterLabel.Size = new Size(992, 24);
            ChapterLabel.TabIndex = 1;
            ChapterLabel.TabStop = false;
            ChapterLabel.Text = "Chapter 1";
            ChapterLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ControlPanel
            // 
            ControlPanel.Controls.Add(RightButton);
            ControlPanel.Controls.Add(LeftButton);
            ControlPanel.Dock = DockStyle.Bottom;
            ControlPanel.Location = new Point(0, 679);
            ControlPanel.Name = "ControlPanel";
            ControlPanel.Size = new Size(992, 48);
            ControlPanel.TabIndex = 2;
            // 
            // RightButton
            // 
            RightButton.BorderWidth = 1;
            RightButton.Checked = false;
            RightButton.Dock = DockStyle.Right;
            RightButton.Font = new Font("Wingdings", 12F, FontStyle.Regular, GraphicsUnit.Point, 2);
            RightButton.HoverBorderColor = Color.Gray;
            RightButton.HoverDirection = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            RightButton.HoverEndColor = Color.FromArgb(224, 224, 224);
            RightButton.HoverFont = new Font("Segoe UI", 9.75F);
            RightButton.HoverForeColor = Color.Black;
            RightButton.HoverStartColor = Color.FromArgb(218, 194, 204);
            RightButton.Image = (Image)resources.GetObject("RightButton.Image");
            RightButton.Location = new Point(944, 0);
            RightButton.Name = "RightButton";
            RightButton.NormalBorderColor = Color.Gray;
            RightButton.NormalDirection = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            RightButton.NormalEndColor = Color.Silver;
            RightButton.NormalFont = new Font("Segoe UI", 9.75F);
            RightButton.NormalForeColor = Color.Black;
            RightButton.NormalStartColor = Color.FromArgb(248, 248, 248);
            RightButton.PressedBorderColor = Color.Gray;
            RightButton.PressedDirection = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            RightButton.PressedEndColor = Color.FromArgb(174, 45, 61);
            RightButton.PressedFont = new Font("Segoe UI", 9.75F);
            RightButton.PressedForeColor = Color.White;
            RightButton.PressedStartColor = Color.Gray;
            RightButton.Size = new Size(48, 48);
            RightButton.TabIndex = 1;
            RightButton.UseVisualStyleBackColor = true;
            // 
            // LeftButton
            // 
            LeftButton.BorderWidth = 1;
            LeftButton.Checked = false;
            LeftButton.Dock = DockStyle.Left;
            LeftButton.Font = new Font("Wingdings", 12F, FontStyle.Regular, GraphicsUnit.Point, 2);
            LeftButton.HoverBorderColor = Color.Gray;
            LeftButton.HoverDirection = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            LeftButton.HoverEndColor = Color.FromArgb(224, 224, 224);
            LeftButton.HoverFont = new Font("Segoe UI", 9.75F);
            LeftButton.HoverForeColor = Color.Black;
            LeftButton.HoverStartColor = Color.FromArgb(218, 194, 204);
            LeftButton.Location = new Point(0, 0);
            LeftButton.Name = "LeftButton";
            LeftButton.NormalBorderColor = Color.Gray;
            LeftButton.NormalDirection = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            LeftButton.NormalEndColor = Color.Silver;
            LeftButton.NormalFont = new Font("Segoe UI", 9.75F);
            LeftButton.NormalForeColor = Color.Black;
            LeftButton.NormalStartColor = Color.FromArgb(248, 248, 248);
            LeftButton.PressedBorderColor = Color.Gray;
            LeftButton.PressedDirection = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            LeftButton.PressedEndColor = Color.FromArgb(174, 45, 61);
            LeftButton.PressedFont = new Font("Segoe UI", 9.75F);
            LeftButton.PressedForeColor = Color.White;
            LeftButton.PressedStartColor = Color.Gray;
            LeftButton.Size = new Size(48, 48);
            LeftButton.TabIndex = 0;
            LeftButton.UseVisualStyleBackColor = true;
            // 
            // ContentText
            // 
            ContentText.BackColor = Color.White;
            ContentText.Dock = DockStyle.Fill;
            ContentText.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ContentText.ForeColor = Color.Black;
            ContentText.Location = new Point(0, 91);
            ContentText.Margin = new Padding(5, 4, 5, 4);
            ContentText.Name = "ContentText";
            ContentText.Size = new Size(992, 588);
            ContentText.TabIndex = 3;
            // 
            // FontPanel
            // 
            FontPanel.Controls.Add(integerTextBox1);
            FontPanel.Controls.Add(SizeLabel);
            FontPanel.Controls.Add(FontList);
            FontPanel.Controls.Add(label1);
            FontPanel.Dock = DockStyle.Top;
            FontPanel.Location = new Point(0, 55);
            FontPanel.Name = "FontPanel";
            FontPanel.Size = new Size(992, 36);
            FontPanel.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 6);
            label1.Name = "label1";
            label1.Size = new Size(44, 21);
            label1.TabIndex = 0;
            label1.Text = "Font:";
            // 
            // FontList
            // 
            FontList.FormattingEnabled = true;
            FontList.Location = new Point(53, 3);
            FontList.Name = "FontList";
            FontList.Size = new Size(196, 29);
            FontList.TabIndex = 1;
            // 
            // SizeLabel
            // 
            SizeLabel.AutoSize = true;
            SizeLabel.Location = new Point(255, 6);
            SizeLabel.Name = "SizeLabel";
            SizeLabel.Size = new Size(41, 21);
            SizeLabel.TabIndex = 2;
            SizeLabel.Text = "Size:";
            // 
            // integerTextBox1
            // 
            integerTextBox1.Location = new Point(302, 3);
            integerTextBox1.Name = "integerTextBox1";
            integerTextBox1.Size = new Size(42, 29);
            integerTextBox1.TabIndex = 3;
            integerTextBox1.Text = "0";
            // 
            // ChapterViewer
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Controls.Add(ContentText);
            Controls.Add(FontPanel);
            Controls.Add(ControlPanel);
            Controls.Add(ChapterLabel);
            Controls.Add(BookLabel);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "ChapterViewerControl";
            ControlPanel.ResumeLayout(false);
            FontPanel.ResumeLayout(false);
            FontPanel.PerformLayout();
            ResumeLayout(false);
        }

        private AdvancedLabel BookLabel;
        private AdvancedLabel ChapterLabel;
        private Panel ControlPanel;
        private AIButton RightButton;
        private AIButton LeftButton;
        private MarkupSnippetViewerControl ContentText;
        private Panel FontPanel;
        private IntegerTextBox integerTextBox1;
        private Label SizeLabel;
        private ComboBox FontList;
        private Label label1;

    }
}
