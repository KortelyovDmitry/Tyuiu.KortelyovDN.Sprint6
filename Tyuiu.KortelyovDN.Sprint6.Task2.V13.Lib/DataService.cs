using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KortelyovDN.Sprint6.Task2.V13.Lib
{
    public class DataService : ISprint6Task2V13
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] valueArray;
            int len = (stopValue - startValue) + 1;
            valueArray = new double[len];
            double y;
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 3.0;

                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Round(Math.Sin(x) + (2.0 * x) / denominator - Math.Cos(x) * 4.0 * x, 2);
                }

                valueArray[count] = y;
                count++;
            }

            return valueArray;
        }
    }
}