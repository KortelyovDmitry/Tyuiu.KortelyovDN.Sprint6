using Tyuiu.KortelyovDN.Sprint6.Task5.V1.Lib;

namespace Tyuiu.KortelyovDN.Sprint6.Task5.V1.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            string tempFile = Path.GetTempFileName();
            try
            {
                File.WriteAllLines(tempFile, new[]
                {
                    "-5.1234",
                    "0",
                    "1.23456",
                    "-0.5",
                    "3.4"
                });

                DataService ds_KDN = new DataService();
                double[] res = ds_KDN.LoadFromDataFile(tempFile);
                double[] wait = { 1.235, 3.4 };

                CollectionAssert.AreEqual(wait, res);
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }
        }
    }
}