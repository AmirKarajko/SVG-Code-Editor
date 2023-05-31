namespace SVG_Code_Editor.Forms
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
            this.x1Label = new System.Windows.Forms.Label();
            this.y1Label = new System.Windows.Forms.Label();
            this.x2Label = new System.Windows.Forms.Label();
            this.y2Label = new System.Windows.Forms.Label();
            this.addButton = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            this.x1NumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.y1NumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.x2NumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.y2NumericUpDown = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.x1NumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.y1NumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.x2NumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.y2NumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // x1Label
            // 
            this.x1Label.AutoSize = true;
            this.x1Label.Location = new System.Drawing.Point(12, 9);
            this.x1Label.Name = "x1Label";
            this.x1Label.Size = new System.Drawing.Size(264, 16);
            this.x1Label.TabIndex = 1;
            this.x1Label.Text = "x1: x-axis coordinate of the line starting point";
            // 
            // y1Label
            // 
            this.y1Label.AutoSize = true;
            this.y1Label.Location = new System.Drawing.Point(12, 53);
            this.y1Label.Name = "y1Label";
            this.y1Label.Size = new System.Drawing.Size(266, 16);
            this.y1Label.TabIndex = 2;
            this.y1Label.Text = "y1: y-axis coordinate of the line starting point";
            // 
            // x2Label
            // 
            this.x2Label.AutoSize = true;
            this.x2Label.Location = new System.Drawing.Point(12, 97);
            this.x2Label.Name = "x2Label";
            this.x2Label.Size = new System.Drawing.Size(262, 16);
            this.x2Label.TabIndex = 4;
            this.x2Label.Text = "x2: x-axis coordinate of the line ending point";
            // 
            // y2Label
            // 
            this.y2Label.AutoSize = true;
            this.y2Label.Location = new System.Drawing.Point(12, 141);
            this.y2Label.Name = "y2Label";
            this.y2Label.Size = new System.Drawing.Size(264, 16);
            this.y2Label.TabIndex = 6;
            this.y2Label.Text = "y2: y-axis coordinate of the line ending point";
            // 
            // addButton
            // 
            this.addButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.addButton.Location = new System.Drawing.Point(12, 190);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(100, 28);
            this.addButton.TabIndex = 8;
            this.addButton.Text = "Add Line";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // closeButton
            // 
            this.closeButton.Location = new System.Drawing.Point(118, 190);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(100, 28);
            this.closeButton.TabIndex = 9;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // x1NumericUpDown
            // 
            this.x1NumericUpDown.DecimalPlaces = 6;
            this.x1NumericUpDown.Location = new System.Drawing.Point(12, 28);
            this.x1NumericUpDown.Name = "x1NumericUpDown";
            this.x1NumericUpDown.Size = new System.Drawing.Size(355, 22);
            this.x1NumericUpDown.TabIndex = 10;
            this.x1NumericUpDown.ValueChanged += new System.EventHandler(this.x1NumericUpDown_ValueChanged);
            // 
            // y1NumericUpDown
            // 
            this.y1NumericUpDown.DecimalPlaces = 6;
            this.y1NumericUpDown.Location = new System.Drawing.Point(12, 72);
            this.y1NumericUpDown.Name = "y1NumericUpDown";
            this.y1NumericUpDown.Size = new System.Drawing.Size(355, 22);
            this.y1NumericUpDown.TabIndex = 11;
            this.y1NumericUpDown.ValueChanged += new System.EventHandler(this.y1NumericUpDown_ValueChanged);
            // 
            // x2NumericUpDown
            // 
            this.x2NumericUpDown.DecimalPlaces = 6;
            this.x2NumericUpDown.Location = new System.Drawing.Point(12, 116);
            this.x2NumericUpDown.Name = "x2NumericUpDown";
            this.x2NumericUpDown.Size = new System.Drawing.Size(355, 22);
            this.x2NumericUpDown.TabIndex = 12;
            this.x2NumericUpDown.ValueChanged += new System.EventHandler(this.x2NumericUpDown_ValueChanged);
            // 
            // y2NumericUpDown
            // 
            this.y2NumericUpDown.DecimalPlaces = 6;
            this.y2NumericUpDown.Location = new System.Drawing.Point(12, 162);
            this.y2NumericUpDown.Name = "y2NumericUpDown";
            this.y2NumericUpDown.Size = new System.Drawing.Size(355, 22);
            this.y2NumericUpDown.TabIndex = 13;
            this.y2NumericUpDown.ValueChanged += new System.EventHandler(this.y2NumericUpDown_ValueChanged);
            // 
            // AddLineForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(379, 228);
            this.Controls.Add(this.y2NumericUpDown);
            this.Controls.Add(this.x2NumericUpDown);
            this.Controls.Add(this.y1NumericUpDown);
            this.Controls.Add(this.x1NumericUpDown);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.addButton);
            this.Controls.Add(this.y2Label);
            this.Controls.Add(this.x2Label);
            this.Controls.Add(this.y1Label);
            this.Controls.Add(this.x1Label);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddLineForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Line";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AddLineForm_FormClosing);
            this.Load += new System.EventHandler(this.AddLineForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.x1NumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.y1NumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.x2NumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.y2NumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label x1Label;
        private System.Windows.Forms.Label y1Label;
        private System.Windows.Forms.Label x2Label;
        private System.Windows.Forms.Label y2Label;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.NumericUpDown x1NumericUpDown;
        private System.Windows.Forms.NumericUpDown y1NumericUpDown;
        private System.Windows.Forms.NumericUpDown x2NumericUpDown;
        private System.Windows.Forms.NumericUpDown y2NumericUpDown;
    }
}