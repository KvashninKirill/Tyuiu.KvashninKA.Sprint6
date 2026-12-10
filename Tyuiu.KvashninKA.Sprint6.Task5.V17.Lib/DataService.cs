using System;
using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KvashninKA.Sprint6.Task5.V17.Lib
{
    public class DataService : ISprint6Task5V17
    {
        public double[] LoadFromDataFile(string path)
        {
            List<double> negativeNumbers = new List<double>();

            if (!File.Exists(path))
            {
                return Array.Empty<double>();
            }

            string[] lines = File.ReadAllLines(path);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split(new char[] { ' ', '\t', ';', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string part in parts)
                {
                    string normalized = part.Trim().Replace(',', '.');

                    if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
                    {
                        if (number < 0)
                        {
                            negativeNumbers.Add(Math.Round(number, 3));
                        }
                    }
                }
            }

            return negativeNumbers.ToArray();
        }
    }
}