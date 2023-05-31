namespace SVG_Code_Editor.Forms
{
    partial class AddEllipseForm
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
            this.cxNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.cyLabel = new System.Windows.Forms.Label();
            this.cyNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.rxLabel = new System.Windows.Forms.Label();
            this.rxNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.ryLabel = new System.Windows.Forms.Label();
            this.ryNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.addButton = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.cxNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cyNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rxNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ryNumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // cxLabel
            // 
            this.cxLabel.AutoSize = true;
            this.cxLabel.Location = new System.Drawing.Point(12, 9);
            this.cxLabel.Name = "cxLabel";
            this.cxLabel.Size = new System.Drawing.Size(150, 16);
            this.cxLabel.TabIndex = 0;
            this.cxLabel.Text = "cx: x radius of the ellipse";
            // 
            // cxNumericUpDown
            // 
            this.cxNumericUpDown.DecimalPlaces = 6;
            this.cxNumericUpDown.Location = new System.Drawing.Point(12, 28);
            this.cxNumericUpDown.Name = "cxNumericUpDown";
            this.cxNumericUpDown.Size = new System.Drawing.Size(355, 22);
            this.cxNumericUpDown.TabIndex = 1;
            this.cxNumericUpDown.ValueChanged += new System.EventHandler(this.cxNumericUpDown_ValueChanged);
            // 
            // cyLabel
            // 
            this.cyLabel.AutoSize = true;
            this.cyLabel.Location = new System.Drawing.Point(12, 53);
            this.cyLabel.Name = "cyLabel";
            this.cyLabel.Size = new System.Drawing.Size(237, 16);
            this.cyLabel.TabIndex = 2;
            this.cyLabel.Text = "cy: y position of the center of the ellipse";
            // 
            // cyNumericUpDown
            // 
            this.cyNumericUpDown.DecimalPlaces = 6;
            this.cyNumericUpDown.Location = new System.Drawing.Point(12, 72);
            this.cyNumericUpDown.Name = "cyNumericUpDown";
            this.cyNumericUpDown.Size = new System.Drawing.Size(355, 22);
            this.cyNumericUpDown.TabIndex = 3;
            this.cyNumericUpDown.ValueChanged += new System.EventHandler(this.cyNumericUpDown_ValueChanged);
            // 
            // rxLabel
            // 
            this.rxLabel.AutoSize = true;
            this.rxLabel.Location = new System.Drawing.Point(12, 97);
            this.rxLabel.Name = "rxLabel";
            this.rxLabel.Size = new System.Drawing.Size(147, 16);
            this.rxLabel.TabIndex = 4;
            this.rxLabel.Text = "rx: x radius of the ellipse";
            // 
            // rxNumericUpDown
            // 
            this.rxNumericUpDown.DecimalPlaces = 6;
            this.rxNumericUpDown.Location = new System.Drawing.Point(12, 116);
            this.rxNumericUpDown.Name = "rxNumericUpDown";
            this.rxNumericUpDown.Size = new System.Drawing.Size(355, 22);
            this.rxNumericUpDown.TabIndex = 5;
            this.rxNumericUpDown.ValueChanged += new System.EventHandler(this.rxNumericUpDown_ValueChanged);
            // 
            // ryLabel
            // 
            this.ryLabel.AutoSize = true;
            this.ryLabel.Location = new System.Drawing.Point(12, 141);
            this.ryLabel.Name = "ryLabel";
            this.ryLabel.Size = new System.Drawing.Size(149, 16);
            this.ryLabel.TabIndex = 6;
            this.ryLabel.Text = "ry: y radius of the ellipse";
            // 
            // ryNumericUpDown
            // 
            this.ryNumericUpDown.DecimalPlaces = 6;
            this.ryNumericUpDown.Location = new System.Drawing.Point(12, 160);
            this.ryNumericUpDown.Name = "ryNumericUpDown";
            this.ryNumericUpDown.Size = new System.Drawing.Size(355, 22);
            this.ryNumericUpDown.TabIndex = 7;
            this.ryNumericUpDown.ValueChanged += new System.EventHandler(this.ryNumericUpDown_ValueChanged);
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(12, 188);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(100, 28);
            this.addButton.TabIndex = 8;
            this.addButton.Text = "Add Ellipse";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // closeButton
            // 
            this.closeButton.Location = new System.Drawing.Point(118, 188);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(100, 28);
            this.closeButton.TabIndex = 9;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // AddEllipseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(379, 228);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.addButton);
            this.Controls.Add(this.ryNumericUpDown);
            this.Controls.Add(this.ryLabel);
            this.Controls.Add(this.rxNumericUpDown);
            this.Controls.Add(this.rxLabel);
            this.Controls.Add(this.cyNumericUpDown);
            this.Controls.Add(this.cyLabel);
            this.Controls.Add(this.cxNumericUpDown);
            this.Controls.Add(this.cxLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddEllipseForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Ellipse";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AddEllipseForm_FormClosing);
            this.Load += new System.EventHandler(this.AddEllipseForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cxNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cyNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rxNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ryNumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label cxLabel;
        private System.Windows.Forms.NumericUpDown cxNumericUpDown;
        private System.Windows.Forms.Label cyLabel;
        private System.Windows.Forms.NumericUpDown cyNumericUpDown;
        private System.Windows.Forms.Label rxLabel;
        private System.Windows.Forms.NumericUpDown rxNumericUpDown;
        private System.Windows.Forms.Label ryLabel;
        private System.Windows.Forms.NumericUpDown ryNumericUpDown;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button closeButton;
    }
}