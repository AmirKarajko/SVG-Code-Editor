namespace SVG_Code_Editor.Forms
{
    partial class AddImageForm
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
            this.xLabel = new System.Windows.Forms.Label();
            this.xNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.yLabel = new System.Windows.Forms.Label();
            this.yNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.widthLabel = new System.Windows.Forms.Label();
            this.widthNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.heightLabel = new System.Windows.Forms.Label();
            this.heightNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.addButton = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            this.hrefLabel = new System.Windows.Forms.Label();
            this.hrefTextBox = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.xNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.yNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.widthNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.heightNumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // xLabel
            // 
            this.xLabel.AutoSize = true;
            this.xLabel.Location = new System.Drawing.Point(12, 9);
            this.xLabel.Name = "xLabel";
            this.xLabel.Size = new System.Drawing.Size(232, 13);
            this.xLabel.TabIndex = 0;
            this.xLabel.Text = "x: positions the image horizontally from the origin";
            // 
            // xNumericUpDown
            // 
            this.xNumericUpDown.DecimalPlaces = 6;
            this.xNumericUpDown.Location = new System.Drawing.Point(12, 25);
            this.xNumericUpDown.Name = "xNumericUpDown";
            this.xNumericUpDown.Size = new System.Drawing.Size(260, 20);
            this.xNumericUpDown.TabIndex = 1;
            this.xNumericUpDown.ValueChanged += new System.EventHandler(this.xNumericUpDown_ValueChanged);
            // 
            // yLabel
            // 
            this.yLabel.AutoSize = true;
            this.yLabel.Location = new System.Drawing.Point(12, 48);
            this.yLabel.Name = "yLabel";
            this.yLabel.Size = new System.Drawing.Size(221, 13);
            this.yLabel.TabIndex = 2;
            this.yLabel.Text = "y: positions the image vertically from the origin";
            // 
            // yNumericUpDown
            // 
            this.yNumericUpDown.DecimalPlaces = 6;
            this.yNumericUpDown.Location = new System.Drawing.Point(12, 64);
            this.yNumericUpDown.Name = "yNumericUpDown";
            this.yNumericUpDown.Size = new System.Drawing.Size(260, 20);
            this.yNumericUpDown.TabIndex = 3;
            this.yNumericUpDown.ValueChanged += new System.EventHandler(this.yNumericUpDown_ValueChanged);
            // 
            // widthLabel
            // 
            this.widthLabel.AutoSize = true;
            this.widthLabel.Location = new System.Drawing.Point(12, 87);
            this.widthLabel.Name = "widthLabel";
            this.widthLabel.Size = new System.Drawing.Size(32, 13);
            this.widthLabel.TabIndex = 4;
            this.widthLabel.Text = "width";
            // 
            // widthNumericUpDown
            // 
            this.widthNumericUpDown.DecimalPlaces = 6;
            this.widthNumericUpDown.Location = new System.Drawing.Point(12, 103);
            this.widthNumericUpDown.Name = "widthNumericUpDown";
            this.widthNumericUpDown.Size = new System.Drawing.Size(260, 20);
            this.widthNumericUpDown.TabIndex = 5;
            this.widthNumericUpDown.ValueChanged += new System.EventHandler(this.widthNumericUpDown_ValueChanged);
            // 
            // heightLabel
            // 
            this.heightLabel.AutoSize = true;
            this.heightLabel.Location = new System.Drawing.Point(12, 126);
            this.heightLabel.Name = "heightLabel";
            this.heightLabel.Size = new System.Drawing.Size(36, 13);
            this.heightLabel.TabIndex = 6;
            this.heightLabel.Text = "height";
            // 
            // heightNumericUpDown
            // 
            this.heightNumericUpDown.DecimalPlaces = 6;
            this.heightNumericUpDown.Location = new System.Drawing.Point(12, 142);
            this.heightNumericUpDown.Name = "heightNumericUpDown";
            this.heightNumericUpDown.Size = new System.Drawing.Size(260, 20);
            this.heightNumericUpDown.TabIndex = 7;
            this.heightNumericUpDown.ValueChanged += new System.EventHandler(this.heightNumericUpDown_ValueChanged);
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(12, 207);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(100, 23);
            this.addButton.TabIndex = 8;
            this.addButton.Text = "Add Image";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // closeButton
            // 
            this.closeButton.Location = new System.Drawing.Point(118, 207);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(100, 23);
            this.closeButton.TabIndex = 9;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // hrefLabel
            // 
            this.hrefLabel.AutoSize = true;
            this.hrefLabel.Location = new System.Drawing.Point(12, 165);
            this.hrefLabel.Name = "hrefLabel";
            this.hrefLabel.Size = new System.Drawing.Size(185, 13);
            this.hrefLabel.TabIndex = 10;
            this.hrefLabel.Text = "href: points at a URL for the image file";
            // 
            // hrefTextBox
            // 
            this.hrefTextBox.Location = new System.Drawing.Point(12, 181);
            this.hrefTextBox.Name = "hrefTextBox";
            this.hrefTextBox.Size = new System.Drawing.Size(260, 20);
            this.hrefTextBox.TabIndex = 11;
            this.hrefTextBox.TextChanged += new System.EventHandler(this.hrefTextBox_TextChanged);
            // 
            // AddImageForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 236);
            this.Controls.Add(this.hrefTextBox);
            this.Controls.Add(this.hrefLabel);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.addButton);
            this.Controls.Add(this.heightNumericUpDown);
            this.Controls.Add(this.heightLabel);
            this.Controls.Add(this.widthNumericUpDown);
            this.Controls.Add(this.widthLabel);
            this.Controls.Add(this.yNumericUpDown);
            this.Controls.Add(this.yLabel);
            this.Controls.Add(this.xNumericUpDown);
            this.Controls.Add(this.xLabel);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddImageForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Image";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AddImageForm_FormClosing);
            this.Load += new System.EventHandler(this.AddImageForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.xNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.yNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.widthNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.heightNumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label xLabel;
        private System.Windows.Forms.NumericUpDown xNumericUpDown;
        private System.Windows.Forms.Label yLabel;
        private System.Windows.Forms.NumericUpDown yNumericUpDown;
        private System.Windows.Forms.Label widthLabel;
        private System.Windows.Forms.NumericUpDown widthNumericUpDown;
        private System.Windows.Forms.Label heightLabel;
        private System.Windows.Forms.NumericUpDown heightNumericUpDown;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.Label hrefLabel;
        private System.Windows.Forms.TextBox hrefTextBox;
    }
}