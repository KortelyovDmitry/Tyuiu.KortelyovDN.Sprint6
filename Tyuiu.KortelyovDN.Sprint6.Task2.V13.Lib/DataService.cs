using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KortelyovDN.Sprint6.Task2.V13.Lib
{
    public class DataService : ISprint6Task2V13
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double y = Math.Sin(x) + ((2.0 * x) / 3.0) - Math.Cos(x) * 4.0 * x;

                if (double.IsNaN(y) || double.IsInfinity(y))
                {
                    y = 0;
                }
                else
                {
                    y = Math.Round(y, 2);
                }

                valueArray[count] = y;
                count++;
            }

            return valueArray;
        }
    }
}