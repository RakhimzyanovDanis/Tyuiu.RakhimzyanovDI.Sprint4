using Tyuiu.RakhimzyanovDI.Sprint4.Task2.V27.Lib;

namespace Tyuiu.RakhimzyanovDI.Sprint4.Task2.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[] numsArry = { 2, 3, 4, 5, 6, 7, 2, 3, 4, 5, 6, 7, 8 };
            int res = ds.Calculate(numsArry);
            int wait = 32;
            Assert.AreEqual(wait, res);
        }
    }
}
