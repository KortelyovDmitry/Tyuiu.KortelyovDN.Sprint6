using Tyuiu.KortelyovDN.Sprint6.Task1.V27.Lib;

namespace Tyuiu.KortelyovDN.Sprint6.Task1.V27.Test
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

            valueWaitArray[0] = 13.81;   
            valueWaitArray[1] = 16.50;   
            valueWaitArray[2] = 13.21;   
            valueWaitArray[3] = 9.76;    
            valueWaitArray[4] = 5.89;    
            valueWaitArray[5] = 2.50;    
            valueWaitArray[6] = 0.0;     
            valueWaitArray[7] = -2.29;   
            valueWaitArray[8] = -5.50;   
            valueWaitArray[9] = -8.56;   
            valueWaitArray[10] = -11.49; 

            double[] res = ds_KDN.GetMassFunction(startValue, stopValue);
            CollectionAssert.AreEqual(valueWaitArray, res);
        }
    }
}