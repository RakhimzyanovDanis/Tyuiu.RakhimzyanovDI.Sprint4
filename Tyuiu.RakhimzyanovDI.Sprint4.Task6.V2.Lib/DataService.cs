using System.Drawing;
using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.RakhimzyanovDI.Sprint4.Task6.V2.Lib
{
    public class DataService : ISprint4Task6V2
    {
        public string[] Calculate(string[] array)
        {
            string[] count = Array.FindAll(array, color => color.Length > 5);
            return count;
        }
    }
}
