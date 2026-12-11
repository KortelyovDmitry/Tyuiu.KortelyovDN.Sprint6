using Tyuiu.KortelyovDN.Sprint6.Task6.V9.Lib;

namespace Tyuiu.KortelyovDN.Sprint6.Task6.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            string tempFile = Path.GetTempFileName();
            try
            {
                File.WriteAllLines(tempFile, new[]
                {
                    "ppppp ssss ttt",
                    "vvvvv ssss prr",
                    "oooooo"
                });

                DataService ds_KDN = new DataService();
                string res = ds_KDN.CollectTextFromFile(tempFile);
                string wait = "ttt prr oooooo";

                Assert.AreEqual(wait, res);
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