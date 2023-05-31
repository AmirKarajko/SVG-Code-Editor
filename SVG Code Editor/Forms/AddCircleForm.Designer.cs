namespace SVG_Code_Editor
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
            this.addButton = new System.Windows.Forms.Button();
            this.cxNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.cyNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.rNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.closeButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.cxNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cyNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rNumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // cxLabel
            // 
            this.cxLabel.AutoSize = true;
            this.cxLabel.Location = new System.Drawing.Point(11, 9);
            this.cxLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.cxLabel.Name = "cxLabel";
            this.cxLabel.Size = new System.Drawing.Size(224, 13);
            this.cxLabel.TabIndex = 3;
            this.cxLabel.Text = "cx: x-axis coordinate of the center of the circle";
            // 
            // cyLabel
            // 
            this.cyLabel.AutoSize = true;
            this.cyLabel.Location = new System.Drawing.Point(11, 46);
            this.cyLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.cyLabel.Name = "cyLabel";
            this.cyLabel.Size = new System.Drawing.Size(224, 13);
            this.cyLabel.TabIndex = 4;
            this.cyLabel.Text = "cy: y-axis coordinate of the center of the circle";
            // 
            // rLabel
            // 
            this.rLabel.AutoSize = true;
            this.rLabel.Location = new System.Drawing.Point(11, 83);
            this.rLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.rLabel.Name = "rLabel";
            this.rLabel.Size = new System.Drawing.Size(102, 13);
            this.rLabel.TabIndex = 5;
            this.rLabel.Text = "r: radius of the circle";
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(11, 122);
            this.addButton.Margin = new System.Windows.Forms.Padding(2);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(75, 23);
            this.addButton.TabIndex = 6;
            this.addButton.Text = "Add Circle";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // cxNumericUpDown
            // 
            this.cxNumericUpDown.DecimalPlaces = 6;
            this.cxNumericUpDown.Location = new System.Drawing.Point(11, 24);
            this.cxNumericUpDown.Margin = new System.Windows.Forms.Padding(2);
            this.cxNumericUpDown.Name = "cxNumericUpDown";
            this.cxNumericUpDown.Size = new System.Drawing.Size(260, 20);
            this.cxNumericUpDown.TabIndex = 8;
            this.cxNumericUpDown.ValueChanged += new System.EventHandler(this.cxNumericUpDown_ValueChanged);
            // 
            // cyNumericUpDown
            // 
            this.cyNumericUpDown.DecimalPlaces = 6;
            this.cyNumericUpDown.Location = new System.Drawing.Point(11, 61);
            this.cyNumericUpDown.Margin = new System.Windows.Forms.Padding(2);
            this.cyNumericUpDown.Name = "cyNumericUpDown";
            this.cyNumericUpDown.Size = new System.Drawing.Size(260, 20);
            this.cyNumericUpDown.TabIndex = 9;
            this.cyNumericUpDown.ValueChanged += new System.EventHandler(this.cyNumericUpDown_ValueChanged);
            // 
            // rNumericUpDown
            // 
            this.rNumericUpDown.DecimalPlaces = 6;
            this.rNumericUpDown.Location = new System.Drawing.Point(11, 98);
            this.rNumericUpDown.Margin = new System.Windows.Forms.Padding(2);
            this.rNumericUpDown.Name = "rNumericUpDown";
            this.rNumericUpDown.Size = new System.Drawing.Size(260, 20);
            this.rNumericUpDown.TabIndex = 10;
            this.rNumericUpDown.ValueChanged += new System.EventHandler(this.rNumericUpDown_ValueChanged);
            // 
            // closeButton
            // 
            this.closeButton.Location = new System.Drawing.Point(90, 122);
            this.closeButton.Margin = new System.Windows.Forms.Padding(2);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(75, 23);
            this.closeButton.TabIndex = 6;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // AddCircleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 151);
            this.Controls.Add(this.rNumericUpDown);
            this.Controls.Add(this.cyNumericUpDown);
            this.Controls.Add(this.cxNumericUpDown);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.addButton);
            this.Controls.Add(this.rLabel);
            this.Controls.Add(this.cyLabel);
            this.Controls.Add(this.cxLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddCircleForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Circle";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AddCircleForm_FormClosing);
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
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.NumericUpDown cxNumericUpDown;
        private System.Windows.Forms.NumericUpDown cyNumericUpDown;
        private System.Windows.Forms.NumericUpDown rNumericUpDown;
        private System.Windows.Forms.Button closeButton;
    }
}