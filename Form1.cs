using System;
using System.Windows.Forms;

namespace Lab10_Matrix
{
    public partial class Form1 : Form
    {
        private SquareMatrix myMatrix;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            int n = (int)nudSize.Value;
            myMatrix = new SquareMatrix(n);
            myMatrix.FillRandom(-5, 15);

            dgvMatrix.ColumnCount = n;
            dgvMatrix.RowCount = n;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    dgvMatrix[j, i].Value = myMatrix[i, j];
                }
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (myMatrix == null) return;
            int sum = myMatrix.SumOfColumnsWithoutNegatives();
            int diag = myMatrix.MaxSumOfParallelDiagonals();
            lblResult.Text = $"Сума: {sum}\nМакс. діагональ: {diag}";
        }

        private void nudSize_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}