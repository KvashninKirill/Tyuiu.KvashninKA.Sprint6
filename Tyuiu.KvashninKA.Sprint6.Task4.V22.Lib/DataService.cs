using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KvashninKA.Sprint6.Task4.V22.Lib
{
    public class DataService : ISprint6Task4V22
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denom = 2.0;
                double y;

                if (Math.Abs(denom) < 1e-12)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Sin(x) + Math.Cos(2 * x) / denom - 1.5 * x;
                    y = Math.Round(y, 2);
                }

                valueArray[index] = y;
                index++;
            }

            return valueArray;
        }
    }
}