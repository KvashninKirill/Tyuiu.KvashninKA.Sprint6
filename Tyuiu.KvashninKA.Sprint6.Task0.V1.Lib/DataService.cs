using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KvashninKA.Sprint6.Task0.V1.Lib
{
    public class DataService : ISprint6Task0V1
    {
        public double Calculate(int x)
        {
            double numerator = x;
            double denominator = Math.Pow(x, 3) + 2;
            double result = numerator / denominator;
            return Math.Round(result, 3);
        }
    }
}