namespace SVG_Editor
{
    partial class AddCircleForm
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
            this.cxTextBox = new System.Windows.Forms.TextBox();
            this.cyTextBox = new System.Windows.Forms.TextBox();
            this.rTextBox = new System.Windows.Forms.TextBox();
            this.cxLabel = new System.Windows.Forms.Label();
            this.cyLabel = new System.Windows.Forms.Label();
            this.rLabel = new System.Windows.Forms.Label();
            this.okButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cxTextBox
            // 
            this.cxTextBox.Location = new System.Drawing.Point(15, 28);
            this.cxTextBox.Name = "cxTextBox";
            this.cxTextBox.Size = new System.Drawing.Size(305, 22);
            this.cxTextBox.TabIndex = 0;
            this.cxTextBox.Text = "0";
            // 
            // cyTextBox
            // 
            this.cyTextBox.Location = new System.Drawing.Point(15, 72);
            this.cyTextBox.Name = "cyTextBox";
            this.cyTextBox.Size = new System.Drawing.Size(305, 22);
            this.cyTextBox.TabIndex = 1;
            this.cyTextBox.Text = "0";
            // 
            // rTextBox
            // 
            this.rTextBox.Location = new System.Drawing.Point(15, 116);
            this.rTextBox.Name = "rTextBox";
            this.rTextBox.Size = new System.Drawing.Size(305, 22);
            this.rTextBox.TabIndex = 2;
            this.rTextBox.Text = "0";
            // 
            // cxLabel
            // 
            this.cxLabel.AutoSize = true;
            this.cxLabel.Location = new System.Drawing.Point(12, 9);
            this.cxLabel.Name = "cxLabel";
            this.cxLabel.Size = new System.Drawing.Size(27, 16);
            this.cxLabel.TabIndex = 3;
            this.cxLabel.Text = "CX:";
            // 
            // cyLabel
            // 
            this.cyLabel.AutoSize = true;
            this.cyLabel.Location = new System.Drawing.Point(12, 53);
            this.cyLabel.Name = "cyLabel";
            this.cyLabel.Size = new System.Drawing.Size(28, 16);
            this.cyLabel.TabIndex = 4;
            this.cyLabel.Text = "CY:";
            // 
            // rLabel
            // 
            this.rLabel.AutoSize = true;
            this.rLabel.Location = new System.Drawing.Point(12, 97);
            this.rLabel.Name = "rLabel";
            this.rLabel.Size = new System.Drawing.Size(20, 16);
            this.rLabel.TabIndex = 5;
            this.rLabel.Text = "R:";
            // 
            // okButton
            // 
            this.okButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.okButton.Location = new System.Drawing.Point(15, 144);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(150, 36);
            this.okButton.TabIndex = 6;
            this.okButton.Text = "OK";
            this.okButton.UseVisualStyleBackColor = true;
            this.okButton.Click += new System.EventHandler(this.okButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(171, 144);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(150, 36);
            this.cancelButton.TabIndex = 7;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // AddCircleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(332, 193);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.okButton);
            this.Controls.Add(this.rLabel);
            this.Controls.Add(this.cyLabel);
            this.Controls.Add(this.cxLabel);
            this.Controls.Add(this.rTextBox);
            this.Controls.Add(this.cyTextBox);
            this.Controls.Add(this.cxTextBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddCircleForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Circle";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox cxTextBox;
        private System.Windows.Forms.TextBox cyTextBox;
        private System.Windows.Forms.TextBox rTextBox;
        private System.Windows.Forms.Label cxLabel;
        private System.Windows.Forms.Label cyLabel;
        private System.Windows.Forms.Label rLabel;
        private System.Windows.Forms.Button okButton;
        private System.Windows.Forms.Button cancelButton;
    }
}