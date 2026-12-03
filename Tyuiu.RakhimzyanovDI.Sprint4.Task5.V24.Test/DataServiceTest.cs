using Tyuiu.RakhimzyanovDI.Sprint4.Task5.V24.Lib;

namespace Tyuiu.RakhimzyanovDI.Sprint4.Task5.V24.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[5, 5]
            {
                { -7, -6, -5, -4, -3 },
                { -2, -1, 1, 1, 2 },
                { 3, 4, 5, 6, 5 },
                { 4, 3, 2, 1, 2 },
                { -1, -2, -3, -4, -5 }
            };

            int res = ds.Calculate(matrix);
            int wait = 13;

            Assert.AreEqual(wait, res);
        }
    }
}
