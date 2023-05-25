namespace SVG_Editor.Forms
{
    partial class AddLineForm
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
            this.x1TextBox = new System.Windows.Forms.TextBox();
            this.x1Label = new System.Windows.Forms.Label();
            this.y1Label = new System.Windows.Forms.Label();
            this.y1TextBox = new System.Windows.Forms.TextBox();
            this.x2Label = new System.Windows.Forms.Label();
            this.x2TextBox = new System.Windows.Forms.TextBox();
            this.y2Label = new System.Windows.Forms.Label();
            this.y2TextBox = new System.Windows.Forms.TextBox();
            this.okButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // x1TextBox
            // 
            this.x1TextBox.Location = new System.Drawing.Point(12, 28);
            this.x1TextBox.Name = "x1TextBox";
            this.x1TextBox.Size = new System.Drawing.Size(306, 22);
            this.x1TextBox.TabIndex = 0;
            this.x1TextBox.Text = "0";
            // 
            // x1Label
            // 
            this.x1Label.AutoSize = true;
            this.x1Label.Location = new System.Drawing.Point(12, 9);
            this.x1Label.Name = "x1Label";
            this.x1Label.Size = new System.Drawing.Size(25, 16);
            this.x1Label.TabIndex = 1;
            this.x1Label.Text = "X1:";
            // 
            // y1Label
            // 
            this.y1Label.AutoSize = true;
            this.y1Label.Location = new System.Drawing.Point(9, 53);
            this.y1Label.Name = "y1Label";
            this.y1Label.Size = new System.Drawing.Size(26, 16);
            this.y1Label.TabIndex = 2;
            this.y1Label.Text = "Y1:";
            // 
            // y1TextBox
            // 
            this.y1TextBox.Location = new System.Drawing.Point(12, 72);
            this.y1TextBox.Name = "y1TextBox";
            this.y1TextBox.Size = new System.Drawing.Size(306, 22);
            this.y1TextBox.TabIndex = 3;
            this.y1TextBox.Text = "0";
            // 
            // x2Label
            // 
            this.x2Label.AutoSize = true;
            this.x2Label.Location = new System.Drawing.Point(9, 97);
            this.x2Label.Name = "x2Label";
            this.x2Label.Size = new System.Drawing.Size(25, 16);
            this.x2Label.TabIndex = 4;
            this.x2Label.Text = "X2:";
            // 
            // x2TextBox
            // 
            this.x2TextBox.Location = new System.Drawing.Point(12, 116);
            this.x2TextBox.Name = "x2TextBox";
            this.x2TextBox.Size = new System.Drawing.Size(306, 22);
            this.x2TextBox.TabIndex = 5;
            this.x2TextBox.Text = "0";
            // 
            // y2Label
            // 
            this.y2Label.AutoSize = true;
            this.y2Label.Location = new System.Drawing.Point(9, 141);
            this.y2Label.Name = "y2Label";
            this.y2Label.Size = new System.Drawing.Size(26, 16);
            this.y2Label.TabIndex = 6;
            this.y2Label.Text = "Y2:";
            // 
            // y2TextBox
            // 
            this.y2TextBox.Location = new System.Drawing.Point(12, 160);
            this.y2TextBox.Name = "y2TextBox";
            this.y2TextBox.Size = new System.Drawing.Size(306, 22);
            this.y2TextBox.TabIndex = 7;
            this.y2TextBox.Text = "0";
            // 
            // okButton
            // 
            this.okButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.okButton.Location = new System.Drawing.Point(12, 188);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(150, 36);
            this.okButton.TabIndex = 8;
            this.okButton.Text = "OK";
            this.okButton.UseVisualStyleBackColor = true;
            this.okButton.Click += new System.EventHandler(this.okButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(168, 188);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(150, 36);
            this.cancelButton.TabIndex = 9;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // AddLineForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(332, 238);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.okButton);
            this.Controls.Add(this.y2TextBox);
            this.Controls.Add(this.y2Label);
            this.Controls.Add(this.x2TextBox);
            this.Controls.Add(this.x2Label);
            this.Controls.Add(this.y1TextBox);
            this.Controls.Add(this.y1Label);
            this.Controls.Add(this.x1Label);
            this.Controls.Add(this.x1TextBox);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddLineForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Line";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox x1TextBox;
        private System.Windows.Forms.Label x1Label;
        private System.Windows.Forms.Label y1Label;
        private System.Windows.Forms.TextBox y1TextBox;
        private System.Windows.Forms.Label x2Label;
        private System.Windows.Forms.TextBox x2TextBox;
        private System.Windows.Forms.Label y2Label;
        private System.Windows.Forms.TextBox y2TextBox;
        private System.Windows.Forms.Button okButton;
        private System.Windows.Forms.Button cancelButton;
    }
}