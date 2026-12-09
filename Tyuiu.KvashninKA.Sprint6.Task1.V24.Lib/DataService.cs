using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KvashninKA.Sprint6.Task1.V24.Lib
{
    public class DataService : ISprint6Task1V24
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denom = x + 1.7;
                double y;

                if (Math.Abs(denom) < 1e-12)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Sin(x) / denom - Math.Cos(x) * 4 * x - 6;
                    y = Math.Round(y, 2);
                }

                valueArray[index] = y;
                index++;
            }

            return valueArray;
        }
    }
}