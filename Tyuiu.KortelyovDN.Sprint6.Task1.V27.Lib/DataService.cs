namespace Tyuiu.KortelyovDN.Sprint6.Task1.V27.Lib
{
    public class DataService
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 2 * x - 2;
                double y;

                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    y = 4 - 2 * x + (2 + Math.Cos(x)) / denominator;
                    y = Math.Round(y, 2);
                }

                valueArray[index] = y;
                index++;
            }

            return valueArray;
        }
    }
}