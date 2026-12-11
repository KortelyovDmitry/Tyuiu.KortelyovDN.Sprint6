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

            int[,] inputMatrix =
            {
                { 1, 2, 3, 4 },
                { 5, 6, 7, 8 },
                { 2, 4, 6, 8 }
            };

            int[,] wait =
            {
                { 1, 2, 3, 4 },
                { 5, 44, 7, 44 },
                { 2, 4, 6, 8 }
            };

            int[,] res = ds.GetMatrix(inputMatrix);
            CollectionAssert.AreEqual(wait, res);
        }
    }
}