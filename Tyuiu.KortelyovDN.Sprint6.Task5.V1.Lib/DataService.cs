using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KortelyovDN.Sprint6.Task5.V1.Lib
{
    public class DataService : ISprint6Task5V1
    {
        public int len = 0;

        public double[] LoadFromDataFile(string path)
        {
            len = 0;

            using (StreamReader reader = new StreamReader(path))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        len++;
                    }
                }
            }

            double[] numsArray = new double[len];
            int index = 0;

            using (StreamReader reader = new StreamReader(path))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        string normalized = line.Trim().Replace(',', '.');
                        double val = Convert.ToDouble(normalized, CultureInfo.InvariantCulture);
                        numsArray[index] = Math.Round(val, 3);
                        index++;
                    }
                }
            }

            numsArray = numsArray
                .Where(val => val > 0)
                .Select(val => Math.Round(val, 3))
                .ToArray();

            return numsArray;
        }
    }
}