using Tyuiu.KortelyovDN.Sprint6.Task2.V13.Lib;

namespace Tyuiu.KortelyovDN.Sprint6.Task2.V13.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds_KDN = new DataService();

            int startValue = -5;
            int stopValue = 5;

            int len = stopValue - startValue + 1;
            double[] valueWaitArray = new double[len];

            for (int i = 0; i < len; i++)
            {
                int x = startValue + i;
                valueWaitArray[i] = Math.Round(Math.Sin(x) + (2.0 * x) / 3.0 - Math.Cos(x) * 4.0 * x, 2);
            }

            double[] res = ds_KDN.GetMassFunction(startValue, stopValue);
            CollectionAssert.AreEqual(valueWaitArray, res);
        }
    }
}