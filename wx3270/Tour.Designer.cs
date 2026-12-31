namespace Wx3270
{
    partial class Tour
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Tour));
            this.arrowPictureBox = new System.Windows.Forms.PictureBox();
            this.outerTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.borderPanel = new System.Windows.Forms.Panel();
            this.innerTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.topRowTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.closeButton = new System.Windows.Forms.Button();
            this.titleLabel = new System.Windows.Forms.Label();
            this.bodyTextBox = new System.Windows.Forms.TextBox();
            this.buttonsTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.stopToursButton = new System.Windows.Forms.Button();
            this.previousButton = new System.Windows.Forms.Button();
            this.nextButton = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.arrowPictureBox)).BeginInit();
            this.outerTableLayoutPanel.SuspendLayout();
            this.borderPanel.SuspendLayout();
            this.innerTableLayoutPanel.SuspendLayout();
            this.topRowTableLayoutPanel.SuspendLayout();
            this.buttonsTableLayoutPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // arrowPictureBox
            // 
            this.arrowPictureBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.arrowPictureBox.Image = global::Wx3270.Properties.Resources.arrow_left_up2;
            this.arrowPictureBox.Location = new System.Drawing.Point(0, 0);
            this.arrowPictureBox.Margin = new System.Windows.Forms.Padding(0);
            this.arrowPictureBox.Name = "arrowPictureBox";
            this.arrowPictureBox.Size = new System.Drawing.Size(48, 48);
            this.arrowPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.arrowPictureBox.TabIndex = 1;
            this.arrowPictureBox.TabStop = false;
            // 
            // outerTableLayoutPanel
            // 
            this.outerTableLayoutPanel.AutoSize = true;
            this.outerTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.outerTableLayoutPanel.ColumnCount = 2;
            this.outerTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.outerTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.outerTableLayoutPanel.Controls.Add(this.borderPanel, 1, 1);
            this.outerTableLayoutPanel.Controls.Add(this.arrowPictureBox, 0, 0);
            this.outerTableLayoutPanel.Location = new System.Drawing.Point(0, 0);
            this.outerTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            this.outerTableLayoutPanel.Name = "outerTableLayoutPanel";
            this.outerTableLayoutPanel.RowCount = 2;
            this.outerTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.outerTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.outerTableLayoutPanel.Size = new System.Drawing.Size(406, 286);
            this.outerTableLayoutPanel.TabIndex = 2;
            // 
            // borderPanel
            // 
            this.borderPanel.AutoSize = true;
            this.borderPanel.BackColor = System.Drawing.Color.RoyalBlue;
            this.borderPanel.Controls.Add(this.innerTableLayoutPanel);
            this.borderPanel.ForeColor = System.Drawing.Color.RoyalBlue;
            this.borderPanel.Location = new System.Drawing.Point(50, 50);
            this.borderPanel.Margin = new System.Windows.Forms.Padding(2);
            this.borderPanel.Name = "borderPanel";
            this.borderPanel.Padding = new System.Windows.Forms.Padding(2);
            this.borderPanel.Size = new System.Drawing.Size(354, 234);
            this.borderPanel.TabIndex = 3;
            // 
            // innerTableLayoutPanel
            // 
            this.innerTableLayoutPanel.AutoSize = true;
            this.innerTableLayoutPanel.BackColor = System.Drawing.Color.GhostWhite;
            this.innerTableLayoutPanel.ColumnCount = 1;
            this.innerTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 350F));
            this.innerTableLayoutPanel.Controls.Add(this.topRowTableLayoutPanel, 0, 0);
            this.innerTableLayoutPanel.Controls.Add(this.bodyTextBox, 0, 1);
            this.innerTableLayoutPanel.Controls.Add(this.buttonsTableLayoutPanel, 0, 2);
            this.innerTableLayoutPanel.Location = new System.Drawing.Point(2, 2);
            this.innerTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            this.innerTableLayoutPanel.Name = "innerTableLayoutPanel";
            this.innerTableLayoutPanel.RowCount = 3;
            this.innerTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.innerTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 162F));
            this.innerTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.innerTableLayoutPanel.Size = new System.Drawing.Size(350, 230);
            this.innerTableLayoutPanel.TabIndex = 3;
            // 
            // topRowTableLayoutPanel
            // 
            this.topRowTableLayoutPanel.BackColor = System.Drawing.Color.GhostWhite;
            this.topRowTableLayoutPanel.ColumnCount = 2;
            this.topRowTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.topRowTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.topRowTableLayoutPanel.Controls.Add(this.closeButton, 1, 0);
            this.topRowTableLayoutPanel.Controls.Add(this.titleLabel, 0, 0);
            this.topRowTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.topRowTableLayoutPanel.ForeColor = System.Drawing.Color.RoyalBlue;
            this.topRowTableLayoutPanel.Location = new System.Drawing.Point(0, 0);
            this.topRowTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            this.topRowTableLayoutPanel.Name = "topRowTableLayoutPanel";
            this.topRowTableLayoutPanel.RowCount = 1;
            this.topRowTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.topRowTableLayoutPanel.Size = new System.Drawing.Size(350, 37);
            this.topRowTableLayoutPanel.TabIndex = 3;
            // 
            // closeButton
            // 
            this.closeButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.closeButton.AutoSize = true;
            this.closeButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.closeButton.Location = new System.Drawing.Point(321, 5);
            this.closeButton.Margin = new System.Windows.Forms.Padding(2);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(27, 27);
            this.closeButton.TabIndex = 3;
            this.closeButton.Text = "X";
            this.toolTip1.SetToolTip(this.closeButton, "Stop this tour");
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.QuitTourButtonClick);
            // 
            // titleLabel
            // 
            this.titleLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.ForeColor = System.Drawing.Color.RoyalBlue;
            this.titleLabel.Location = new System.Drawing.Point(52, 9);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(214, 18);
            this.titleLabel.TabIndex = 5;
            this.titleLabel.Text = "`Tour: wx3270 Main Screen";
            // 
            // bodyTextBox
            // 
            this.bodyTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.bodyTextBox.BackColor = System.Drawing.Color.GhostWhite;
            this.bodyTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.bodyTextBox.Location = new System.Drawing.Point(4, 39);
            this.bodyTextBox.Margin = new System.Windows.Forms.Padding(4, 2, 2, 5);
            this.bodyTextBox.Multiline = true;
            this.bodyTextBox.Name = "bodyTextBox";
            this.bodyTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.bodyTextBox.Size = new System.Drawing.Size(344, 155);
            this.bodyTextBox.TabIndex = 3;
            this.bodyTextBox.Text = resources.GetString("bodyTextBox.Text");
            this.bodyTextBox.Enter += new System.EventHandler(this.TextBoxEnter);
            // 
            // buttonsTableLayoutPanel
            // 
            this.buttonsTableLayoutPanel.AutoSize = true;
            this.buttonsTableLayoutPanel.BackColor = System.Drawing.Color.GhostWhite;
            this.buttonsTableLayoutPanel.ColumnCount = 3;
            this.buttonsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.buttonsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.buttonsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.buttonsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 15F));
            this.buttonsTableLayoutPanel.Controls.Add(this.stopToursButton, 1, 0);
            this.buttonsTableLayoutPanel.Controls.Add(this.previousButton, 0, 0);
            this.buttonsTableLayoutPanel.Controls.Add(this.nextButton, 2, 0);
            this.buttonsTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonsTableLayoutPanel.ForeColor = System.Drawing.Color.RoyalBlue;
            this.buttonsTableLayoutPanel.Location = new System.Drawing.Point(0, 199);
            this.buttonsTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            this.buttonsTableLayoutPanel.Name = "buttonsTableLayoutPanel";
            this.buttonsTableLayoutPanel.RowCount = 1;
            this.buttonsTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.buttonsTableLayoutPanel.Size = new System.Drawing.Size(350, 31);
            this.buttonsTableLayoutPanel.TabIndex = 3;
            // 
            // stopToursButton
            // 
            this.stopToursButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.stopToursButton.AutoSize = true;
            this.stopToursButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.stopToursButton.ForeColor = System.Drawing.Color.RoyalBlue;
            this.stopToursButton.Location = new System.Drawing.Point(123, 2);
            this.stopToursButton.Margin = new System.Windows.Forms.Padding(2);
            this.stopToursButton.Name = "stopToursButton";
            this.stopToursButton.Size = new System.Drawing.Size(101, 27);
            this.stopToursButton.TabIndex = 1;
            this.stopToursButton.Text = "Stop all tours";
            this.toolTip1.SetToolTip(this.stopToursButton, "Stop displaying tours automatically");
            this.stopToursButton.UseVisualStyleBackColor = true;
            this.stopToursButton.Click += new System.EventHandler(this.StopToursButtonClick);
            // 
            // previousButton
            // 
            this.previousButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.previousButton.AutoSize = true;
            this.previousButton.ForeColor = System.Drawing.Color.RoyalBlue;
            this.previousButton.Location = new System.Drawing.Point(2, 2);
            this.previousButton.Margin = new System.Windows.Forms.Padding(2);
            this.previousButton.Name = "previousButton";
            this.previousButton.Size = new System.Drawing.Size(91, 27);
            this.previousButton.TabIndex = 0;
            this.previousButton.Text = "← Previous";
            this.toolTip1.SetToolTip(this.previousButton, "Move to the previous item on the tour");
            this.previousButton.UseVisualStyleBackColor = true;
            this.previousButton.Click += new System.EventHandler(this.PreviousClick);
            // 
            // nextButton
            // 
            this.nextButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.nextButton.AutoSize = true;
            this.nextButton.ForeColor = System.Drawing.Color.RoyalBlue;
            this.nextButton.Location = new System.Drawing.Point(284, 2);
            this.nextButton.Margin = new System.Windows.Forms.Padding(2);
            this.nextButton.Name = "nextButton";
            this.nextButton.Size = new System.Drawing.Size(64, 27);
            this.nextButton.TabIndex = 2;
            this.nextButton.Text = "Next →";
            this.toolTip1.SetToolTip(this.nextButton, "Move to the next item on the tour");
            this.nextButton.UseVisualStyleBackColor = true;
            this.nextButton.Click += new System.EventHandler(this.NextClick);
            // 
            // Tour
            // 
            this.AcceptButton = this.nextButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackgroundImage = global::Wx3270.Properties.Resources.Transparent1;
            this.CancelButton = this.closeButton;
            this.ClientSize = new System.Drawing.Size(808, 366);
            this.ControlBox = false;
            this.Controls.Add(this.outerTableLayoutPanel);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Tour";
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Tour";
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.TourKeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.arrowPictureBox)).EndInit();
            this.outerTableLayoutPanel.ResumeLayout(false);
            this.outerTableLayoutPanel.PerformLayout();
            this.borderPanel.ResumeLayout(false);
            this.borderPanel.PerformLayout();
            this.innerTableLayoutPanel.ResumeLayout(false);
            this.innerTableLayoutPanel.PerformLayout();
            this.topRowTableLayoutPanel.ResumeLayout(false);
            this.topRowTableLayoutPanel.PerformLayout();
            this.buttonsTableLayoutPanel.ResumeLayout(false);
            this.buttonsTableLayoutPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox arrowPictureBox;
        private System.Windows.Forms.TableLayoutPanel outerTableLayoutPanel;
        private System.Windows.Forms.TableLayoutPanel innerTableLayoutPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Button previousButton;
        private System.Windows.Forms.Button nextButton;
        private System.Windows.Forms.TableLayoutPanel buttonsTableLayoutPanel;
        private System.Windows.Forms.TextBox bodyTextBox;
        private System.Windows.Forms.Panel borderPanel;
        private System.Windows.Forms.Button stopToursButton;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.TableLayoutPanel topRowTableLayoutPanel;
        private System.Windows.Forms.Button closeButton;
    }
}