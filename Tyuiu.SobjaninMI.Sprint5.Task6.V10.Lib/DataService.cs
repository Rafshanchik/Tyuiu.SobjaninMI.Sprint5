using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.SobjaninMI.Sprint5.Task6.V10.Lib
{
    public class DataService : ISprint5Task6V10
    {
        public int LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            int wordLength = 0;
            int count = 0;

            foreach (char symbol in text)
            {
                if (char.IsLetter(symbol))
                {
                    wordLength++;
                }
                else
                {
                    if (wordLength == 4)
                    {
                        count++;
                    }

                    wordLength = 0;
                }
            }

            if (wordLength == 4)
            {
                count++;
            }

            return count;
        }
    }
}
