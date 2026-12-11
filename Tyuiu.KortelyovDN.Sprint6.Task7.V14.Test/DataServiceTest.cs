using Tyuiu.KortelyovDN.Sprint6.Task7.V14.Lib;

namespace Tyuiu.KortelyovDN.Sprint6.Task7.V14.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();

            string path = Path.GetTempFileName();
            string testData = "1;2;3;4\n5;6;7;8\n2;4;6;8";
            File.WriteAllText(path, testData);

            int[,] wait =
            {
                { 1, 2, 3, 4 },
                { 5, 44, 7, 44 },
                { 2, 4, 6, 8 }
            };

            int[,] res = ds.GetMatrix(path);

            if (File.Exists(path))
            {
                File.Delete(path);
            }

            CollectionAssert.AreEqual(wait, res);
        }

        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = @"InPutFileTask7V14.csv";

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;

        }
    }
}