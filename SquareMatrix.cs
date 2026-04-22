using System;

namespace Lab10_Matrix
{
    public class SquareMatrix
    {
        private int[,] matrix;
        public int Size { get; private set; }

        public int this[int i, int j]
        {
            get => matrix[i, j];
            set => matrix[i, j] = value;
        }

        public SquareMatrix(int size)
        {
            Size = size;
            matrix = new int[Size, Size];
        }

        public void FillRandom(int min, int max)
        {
            Random rand = new Random();
            for (int i = 0; i < Size; i++)
                for (int j = 0; j < Size; j++)
                    matrix[i, j] = rand.Next(min, max + 1);
        }

        public int SumOfColumnsWithoutNegatives()
        {
            int totalSum = 0;
            for (int j = 0; j < Size; j++)
            {
                bool hasNegative = false;
                int currentSum = 0;
                for (int i = 0; i < Size; i++)
                {
                    if (matrix[i, j] < 0) { hasNegative = true; break; }
                    currentSum += matrix[i, j];
                }
                if (!hasNegative) totalSum += currentSum;
            }
            return totalSum;
        }

        public int MaxSumOfParallelDiagonals()
        {
            int maxSum = int.MinValue;
            for (int k = -(Size - 1); k <= (Size - 1); k++)
            {
                if (k == 0) continue;
                int currentSum = 0;
                for (int i = 0; i < Size; i++)
                {
                    int j = i - k;
                    if (j >= 0 && j < Size) currentSum += matrix[i, j];
                }
                if (currentSum > maxSum) maxSum = currentSum;
            }
            return maxSum;
        }
    }
}