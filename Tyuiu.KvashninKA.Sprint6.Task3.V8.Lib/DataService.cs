using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KvashninKA.Sprint6.Task3.V8.Lib
{
    public class DataService : ISprint6Task3V8
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            int[,] result = (int[,])matrix.Clone();

            int targetRow = 3; 
            if (targetRow < rows)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (result[targetRow, j] % 2 == 0)
                    {
                        result[targetRow, j] = 0;
                    }
                }
            }

            return result;
        }
    }
}