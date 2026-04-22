namespace Lab10_Matrix
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            nudSize = new NumericUpDown();
            btnGenerate = new Button();
            btnCalculate = new Button();
            dgvMatrix = new DataGridView();
            lblResult = new Label();
            ((System.ComponentModel.ISupportInitialize)nudSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMatrix).BeginInit();
            SuspendLayout();
            // 
            // nudSize
            // 
            nudSize.Location = new Point(54, 301);
            nudSize.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSize.Name = "nudSize";
            nudSize.Size = new Size(125, 23);
            nudSize.TabIndex = 0;
            nudSize.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudSize.ValueChanged += nudSize_ValueChanged;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(54, 342);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(125, 43);
            btnGenerate.TabIndex = 1;
            btnGenerate.Text = "Згенерувати";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(646, 338);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(125, 47);
            btnCalculate.TabIndex = 2;
            btnCalculate.Text = "Розрахувати";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // dgvMatrix
            // 
            dgvMatrix.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMatrix.Location = new Point(12, 12);
            dgvMatrix.Name = "dgvMatrix";
            dgvMatrix.Size = new Size(776, 283);
            dgvMatrix.TabIndex = 3;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(646, 309);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(0, 15);
            lblResult.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(802, 397);
            Controls.Add(lblResult);
            Controls.Add(dgvMatrix);
            Controls.Add(btnCalculate);
            Controls.Add(btnGenerate);
            Controls.Add(nudSize);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)nudSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMatrix).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown nudSize;
        private Button btnGenerate;
        private Button btnCalculate;
        private DataGridView dgvMatrix;
        private Label lblResult;
    }
}
