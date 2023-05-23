namespace SVG_Editor.Forms
{
    partial class NewForm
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
            this.sizeXTextBox = new System.Windows.Forms.TextBox();
            this.sizeXLabel = new System.Windows.Forms.Label();
            this.sizeYLabel = new System.Windows.Forms.Label();
            this.sizeYTextBox = new System.Windows.Forms.TextBox();
            this.okButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // sizeXTextBox
            // 
            this.sizeXTextBox.Location = new System.Drawing.Point(15, 28);
            this.sizeXTextBox.Name = "sizeXTextBox";
            this.sizeXTextBox.Size = new System.Drawing.Size(305, 22);
            this.sizeXTextBox.TabIndex = 0;
            this.sizeXTextBox.Text = "512";
            // 
            // sizeXLabel
            // 
            this.sizeXLabel.AutoSize = true;
            this.sizeXLabel.Location = new System.Drawing.Point(12, 9);
            this.sizeXLabel.Name = "sizeXLabel";
            this.sizeXLabel.Size = new System.Drawing.Size(47, 16);
            this.sizeXLabel.TabIndex = 1;
            this.sizeXLabel.Text = "Size X:";
            // 
            // sizeYLabel
            // 
            this.sizeYLabel.AutoSize = true;
            this.sizeYLabel.Location = new System.Drawing.Point(12, 53);
            this.sizeYLabel.Name = "sizeYLabel";
            this.sizeYLabel.Size = new System.Drawing.Size(48, 16);
            this.sizeYLabel.TabIndex = 2;
            this.sizeYLabel.Text = "Size Y:";
            // 
            // sizeYTextBox
            // 
            this.sizeYTextBox.Location = new System.Drawing.Point(15, 72);
            this.sizeYTextBox.Name = "sizeYTextBox";
            this.sizeYTextBox.Size = new System.Drawing.Size(305, 22);
            this.sizeYTextBox.TabIndex = 3;
            this.sizeYTextBox.Text = "512";
            // 
            // okButton
            // 
            this.okButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.okButton.Location = new System.Drawing.Point(15, 100);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(305, 40);
            this.okButton.TabIndex = 4;
            this.okButton.Text = "OK";
            this.okButton.UseVisualStyleBackColor = true;
            this.okButton.Click += new System.EventHandler(this.okButton_Click);
            // 
            // NewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(332, 153);
            this.Controls.Add(this.okButton);
            this.Controls.Add(this.sizeYTextBox);
            this.Controls.Add(this.sizeYLabel);
            this.Controls.Add(this.sizeXLabel);
            this.Controls.Add(this.sizeXTextBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "NewForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "New";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox sizeXTextBox;
        private System.Windows.Forms.Label sizeXLabel;
        private System.Windows.Forms.Label sizeYLabel;
        private System.Windows.Forms.TextBox sizeYTextBox;
        private System.Windows.Forms.Button okButton;
    }
}