using System;
using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KvashninKA.Sprint6.Task7.V10.Lib
{
    public class DataService : ISprint6Task7V10
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            int rows = lines.Length;
            int cols = lines[0].Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Length;

            int[,] matrix = new int[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                string[] values = lines[r].Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                for (int c = 0; c < cols; c++)
                {
                    matrix[r, c] = Convert.ToInt32(values[c]);
                }
            }

            int targetRow = 4; // 5-я строка (индекс 4 при нумерации с 0)
            if (rows > targetRow)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (matrix[targetRow, c] >= 5 && matrix[targetRow, c] <= 10)
                    {
                        matrix[targetRow, c] = 0;
                    }
                }
            }

            return matrix;
        }
    }
}