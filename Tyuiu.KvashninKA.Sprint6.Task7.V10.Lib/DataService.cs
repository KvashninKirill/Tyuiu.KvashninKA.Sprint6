using System;
using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KvashninKA.Sprint6.Task7.V10.Lib
{
    public class DataService : ISprint6Task7V10
    {
        public int[,] GetMatrix(string path)
        {
            string[] rawLines = File.ReadAllLines(path);
            string[] lines = rawLines
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .ToArray();

            if (lines.Length == 0)
            {
                return new int[0, 0];
            }

            char[] separators = new char[] { ';', '\t', ',' };
            int rows = lines.Length;
            int cols = lines[0]
                .Split(separators, StringSplitOptions.RemoveEmptyEntries)
                .Length;

            int[,] matrix = new int[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                string[] values = lines[r]
                    .Split(separators, StringSplitOptions.RemoveEmptyEntries);

                for (int c = 0; c < cols; c++)
                {
                    if (c < values.Length)
                    {
                        matrix[r, c] = Convert.ToInt32(values[c].Trim());
                    }
                    else
                    {
                        matrix[r, c] = 0;
                    }
                }
            }

            int targetRow = 4; 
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