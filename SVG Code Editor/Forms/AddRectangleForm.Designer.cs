namespace SVG_Code_Editor
{
    partial class AddRectangleForm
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
            this.yLabel = new System.Windows.Forms.Label();
            this.widthLabel = new System.Windows.Forms.Label();
            this.heightLabel = new System.Windows.Forms.Label();
            this.rxLabel = new System.Windows.Forms.Label();
            this.addButton = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            this.xNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.yNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.widthNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.heightNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.rxNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.ryNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.ryLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.xNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.yNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.widthNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.heightNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rxNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ryNumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // xLabel
            // 
            this.xLabel.AutoSize = true;
            this.xLabel.Location = new System.Drawing.Point(12, 9);
            this.xLabel.Name = "xLabel";
            this.xLabel.Size = new System.Drawing.Size(152, 16);
            this.xLabel.TabIndex = 1;
            this.xLabel.Text = "x: x coordinate of the rect";
            // 
            // yLabel
            // 
            this.yLabel.AutoSize = true;
            this.yLabel.Location = new System.Drawing.Point(12, 53);
            this.yLabel.Name = "yLabel";
            this.yLabel.Size = new System.Drawing.Size(154, 16);
            this.yLabel.TabIndex = 2;
            this.yLabel.Text = "y: y coordinate of the rect";
            // 
            // widthLabel
            // 
            this.widthLabel.AutoSize = true;
            this.widthLabel.Location = new System.Drawing.Point(12, 97);
            this.widthLabel.Name = "widthLabel";
            this.widthLabel.Size = new System.Drawing.Size(133, 16);
            this.widthLabel.TabIndex = 3;
            this.widthLabel.Text = "width: width of the rect";
            // 
            // heightLabel
            // 
            this.heightLabel.AutoSize = true;
            this.heightLabel.Location = new System.Drawing.Point(12, 141);
            this.heightLabel.Name = "heightLabel";
            this.heightLabel.Size = new System.Drawing.Size(145, 16);
            this.heightLabel.TabIndex = 4;
            this.heightLabel.Text = "height: height of the rect";
            // 
            // rxLabel
            // 
            this.rxLabel.AutoSize = true;
            this.rxLabel.Location = new System.Drawing.Point(12, 185);
            this.rxLabel.Name = "rxLabel";
            this.rxLabel.Size = new System.Drawing.Size(221, 16);
            this.rxLabel.TabIndex = 8;
            this.rxLabel.Text = "rx: horizontal corner radius of the rect";
            // 
            // addButton
            // 
            this.addButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.addButton.Location = new System.Drawing.Point(12, 276);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(120, 28);
            this.addButton.TabIndex = 10;
            this.addButton.Text = "Add Rectangle";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // closeButton
            // 
            this.closeButton.Location = new System.Drawing.Point(138, 276);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(100, 28);
            this.closeButton.TabIndex = 11;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // xNumericUpDown
            // 
            this.xNumericUpDown.DecimalPlaces = 6;
            this.xNumericUpDown.Location = new System.Drawing.Point(12, 28);
            this.xNumericUpDown.Name = "xNumericUpDown";
            this.xNumericUpDown.Size = new System.Drawing.Size(355, 22);
            this.xNumericUpDown.TabIndex = 12;
            this.xNumericUpDown.ValueChanged += new System.EventHandler(this.xNumericUpDown_ValueChanged);
            // 
            // yNumericUpDown
            // 
            this.yNumericUpDown.DecimalPlaces = 6;
            this.yNumericUpDown.Location = new System.Drawing.Point(12, 72);
            this.yNumericUpDown.Name = "yNumericUpDown";
            this.yNumericUpDown.Size = new System.Drawing.Size(355, 22);
            this.yNumericUpDown.TabIndex = 13;
            this.yNumericUpDown.ValueChanged += new System.EventHandler(this.yNumericUpDown_ValueChanged);
            // 
            // widthNumericUpDown
            // 
            this.widthNumericUpDown.DecimalPlaces = 6;
            this.widthNumericUpDown.Location = new System.Drawing.Point(12, 116);
            this.widthNumericUpDown.Name = "widthNumericUpDown";
            this.widthNumericUpDown.Size = new System.Drawing.Size(355, 22);
            this.widthNumericUpDown.TabIndex = 14;
            this.widthNumericUpDown.ValueChanged += new System.EventHandler(this.widthNumericUpDown_ValueChanged);
            // 
            // heightNumericUpDown
            // 
            this.heightNumericUpDown.DecimalPlaces = 6;
            this.heightNumericUpDown.Location = new System.Drawing.Point(12, 160);
            this.heightNumericUpDown.Name = "heightNumericUpDown";
            this.heightNumericUpDown.Size = new System.Drawing.Size(355, 22);
            this.heightNumericUpDown.TabIndex = 15;
            this.heightNumericUpDown.ValueChanged += new System.EventHandler(this.heightNumericUpDown_ValueChanged);
            // 
            // rxNumericUpDown
            // 
            this.rxNumericUpDown.Location = new System.Drawing.Point(12, 204);
            this.rxNumericUpDown.Name = "rxNumericUpDown";
            this.rxNumericUpDown.Size = new System.Drawing.Size(355, 22);
            this.rxNumericUpDown.TabIndex = 16;
            this.rxNumericUpDown.ValueChanged += new System.EventHandler(this.rxNumericUpDown_ValueChanged);
            // 
            // ryNumericUpDown
            // 
            this.ryNumericUpDown.Location = new System.Drawing.Point(12, 248);
            this.ryNumericUpDown.Name = "ryNumericUpDown";
            this.ryNumericUpDown.Size = new System.Drawing.Size(355, 22);
            this.ryNumericUpDown.TabIndex = 17;
            this.ryNumericUpDown.ValueChanged += new System.EventHandler(this.ryNumericUpDown_ValueChanged);
            // 
            // ryLabel
            // 
            this.ryLabel.AutoSize = true;
            this.ryLabel.Location = new System.Drawing.Point(12, 229);
            this.ryLabel.Name = "ryLabel";
            this.ryLabel.Size = new System.Drawing.Size(208, 16);
            this.ryLabel.TabIndex = 18;
            this.ryLabel.Text = "ry: vertical corner radius of the rect";
            // 
            // AddRectangleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(379, 313);
            this.Controls.Add(this.ryLabel);
            this.Controls.Add(this.ryNumericUpDown);
            this.Controls.Add(this.rxNumericUpDown);
            this.Controls.Add(this.heightNumericUpDown);
            this.Controls.Add(this.widthNumericUpDown);
            this.Controls.Add(this.yNumericUpDown);
            this.Controls.Add(this.xNumericUpDown);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.addButton);
            this.Controls.Add(this.rxLabel);
            this.Controls.Add(this.heightLabel);
            this.Controls.Add(this.widthLabel);
            this.Controls.Add(this.yLabel);
            this.Controls.Add(this.xLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddRectangleForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Rectangle";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AddRectangleForm_FormClosing);
            this.Load += new System.EventHandler(this.AddRectangleForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.xNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.yNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.widthNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.heightNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rxNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ryNumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label xLabel;
        private System.Windows.Forms.Label yLabel;
        private System.Windows.Forms.Label widthLabel;
        private System.Windows.Forms.Label heightLabel;
        private System.Windows.Forms.Label rxLabel;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.NumericUpDown xNumericUpDown;
        private System.Windows.Forms.NumericUpDown yNumericUpDown;
        private System.Windows.Forms.NumericUpDown widthNumericUpDown;
        private System.Windows.Forms.NumericUpDown heightNumericUpDown;
        private System.Windows.Forms.NumericUpDown rxNumericUpDown;
        private System.Windows.Forms.NumericUpDown ryNumericUpDown;
        private System.Windows.Forms.Label ryLabel;
    }
}