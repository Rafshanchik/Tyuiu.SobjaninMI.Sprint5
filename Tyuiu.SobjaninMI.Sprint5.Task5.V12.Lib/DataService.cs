using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.SobjaninMI.Sprint5.Task5.V12.Lib
{
    public class DataService : ISprint5Task5V12
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            char[] separators = { ' ', '\t', '\r', '\n', ';', ',' };
            string[] values = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            long positiveSum = 0;
            long negativeSum = 0;

            foreach (string value in values)
            {
                if (!int.TryParse(value, out int number))
                {
                    continue;
                }

                if (number > 0)
                {
                    positiveSum += number;
                }
                else if (number < 0)
                {
                    negativeSum += number;
                }
            }

            return positiveSum - negativeSum;
        }
    }
}
