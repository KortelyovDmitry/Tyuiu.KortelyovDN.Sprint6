using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KortelyovDN.Sprint6.Task4.V10.Lib
{
    public class DataService : ISprint6Task4V10
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = Math.Sin(x) + 3.0;
                double y;

                if (Math.Abs(denominator) < 1e-12)
                {
                    y = 0;
                }
                else
                {
                    y = ((5.0 * x + 2.5) / denominator) + 2.0 * x + Math.Cos(x);
                    if (double.IsNaN(y) || double.IsInfinity(y))
                    {
                        y = 0;
                    }
                    else
                    {
                        y = Math.Round(y, 2);
                    }
                }

                valueArray[count] = y;
                count++;
            }

            return valueArray;
        }
    }
}