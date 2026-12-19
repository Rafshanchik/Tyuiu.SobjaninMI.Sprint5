using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.SobjaninMI.Sprint5.Task4.V17.Lib
{
    public class DataService : ISprint5Task4V17
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path).Replace(',', '.');
            double x = double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);

            double result = Math.Sin(2 / (3 * x)) + x * x;
            return Math.Round(result, 3);
        }
    }
}
