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
            this.cxLabel = new System.Windows.Forms.Label();
            this.cyLabel = new System.Windows.Forms.Label();
            this.rLabel = new System.Windows.Forms.Label();
            this.okButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.cxNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.cyNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.rNumericUpDown = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.cxNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cyNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rNumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // cxLabel
            // 
            this.cxLabel.AutoSize = true;
            this.cxLabel.Location = new System.Drawing.Point(12, 9);
            this.cxLabel.Name = "cxLabel";
            this.cxLabel.Size = new System.Drawing.Size(61, 16);
            this.cxLabel.TabIndex = 3;
            this.cxLabel.Text = "CircleCX:";
            // 
            // cyLabel
            // 
            this.cyLabel.AutoSize = true;
            this.cyLabel.Location = new System.Drawing.Point(12, 53);
            this.cyLabel.Name = "cyLabel";
            this.cyLabel.Size = new System.Drawing.Size(62, 16);
            this.cyLabel.TabIndex = 4;
            this.cyLabel.Text = "CircleCY:";
            // 
            // rLabel
            // 
            this.rLabel.AutoSize = true;
            this.rLabel.Location = new System.Drawing.Point(12, 97);
            this.rLabel.Name = "rLabel";
            this.rLabel.Size = new System.Drawing.Size(54, 16);
            this.rLabel.TabIndex = 5;
            this.rLabel.Text = "CircleR:";
            // 
            // okButton
            // 
            this.okButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.okButton.Location = new System.Drawing.Point(12, 144);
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
            this.cancelButton.Location = new System.Drawing.Point(171, 145);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(150, 36);
            this.cancelButton.TabIndex = 7;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // cxNumericUpDown
            // 
            this.cxNumericUpDown.DecimalPlaces = 6;
            this.cxNumericUpDown.Location = new System.Drawing.Point(12, 28);
            this.cxNumericUpDown.Name = "cxNumericUpDown";
            this.cxNumericUpDown.Size = new System.Drawing.Size(308, 22);
            this.cxNumericUpDown.TabIndex = 8;
            this.cxNumericUpDown.ValueChanged += new System.EventHandler(this.cxNumericUpDown_ValueChanged);
            // 
            // cyNumericUpDown
            // 
            this.cyNumericUpDown.DecimalPlaces = 6;
            this.cyNumericUpDown.Location = new System.Drawing.Point(12, 72);
            this.cyNumericUpDown.Name = "cyNumericUpDown";
            this.cyNumericUpDown.Size = new System.Drawing.Size(308, 22);
            this.cyNumericUpDown.TabIndex = 9;
            this.cyNumericUpDown.ValueChanged += new System.EventHandler(this.cyNumericUpDown_ValueChanged);
            // 
            // rNumericUpDown
            // 
            this.rNumericUpDown.DecimalPlaces = 6;
            this.rNumericUpDown.Location = new System.Drawing.Point(12, 116);
            this.rNumericUpDown.Name = "rNumericUpDown";
            this.rNumericUpDown.Size = new System.Drawing.Size(308, 22);
            this.rNumericUpDown.TabIndex = 10;
            this.rNumericUpDown.ValueChanged += new System.EventHandler(this.rNumericUpDown_ValueChanged);
            // 
            // AddCircleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(332, 193);
            this.Controls.Add(this.rNumericUpDown);
            this.Controls.Add(this.cyNumericUpDown);
            this.Controls.Add(this.cxNumericUpDown);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.okButton);
            this.Controls.Add(this.rLabel);
            this.Controls.Add(this.cyLabel);
            this.Controls.Add(this.cxLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddCircleForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Circle";
            this.Load += new System.EventHandler(this.AddCircleForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cxNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cyNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rNumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label cxLabel;
        private System.Windows.Forms.Label cyLabel;
        private System.Windows.Forms.Label rLabel;
        private System.Windows.Forms.Button okButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.NumericUpDown cxNumericUpDown;
        private System.Windows.Forms.NumericUpDown cyNumericUpDown;
        private System.Windows.Forms.NumericUpDown rNumericUpDown;
    }
}