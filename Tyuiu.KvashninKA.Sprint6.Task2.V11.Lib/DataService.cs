using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KvashninKA.Sprint6.Task2.V11.Lib
{
    public class DataService : ISprint6Task2V11
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denom = x + 1;
                double y;

                if (Math.Abs(denom) < 1e-12)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Cos(x) / denom - Math.Cos(x) * 1.3 + 3 * x;
                    y = Math.Round(y, 2);
                }

                valueArray[index] = y;
                index++;
            }

            return valueArray;
        }
    }
}