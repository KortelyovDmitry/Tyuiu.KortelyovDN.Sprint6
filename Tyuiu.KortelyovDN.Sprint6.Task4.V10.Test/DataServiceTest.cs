using Tyuiu.KortelyovDN.Sprint6.Task4.V10.Lib;

namespace Tyuiu.KortelyovDN.Sprint6.Task4.V10.Test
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

            double[] res = ds_KDN.GetMassFunction(startValue, stopValue);

            Assert.AreEqual(11, res.Length);
        }
    }
}