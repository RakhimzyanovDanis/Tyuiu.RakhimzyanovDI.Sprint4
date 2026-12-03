using Tyuiu.RakhimzyanovDI.Sprint4.Task6.V2.Lib;

namespace Tyuiu.RakhimzyanovDI.Sprint4.Task6.V2.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            var color = new string[] {"Белый", "Черный", "Зеленый", "Синий", "Красный", "Желтый", "Фиолетовый" };
            string[] res = ds.Calculate(color);
            int wait = 5;
            Assert.AreEqual(wait, res.Length);
        }
    }
}
