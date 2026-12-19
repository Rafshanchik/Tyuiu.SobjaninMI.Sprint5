using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.SobjaninMI.Sprint5.Task2.V20.Lib
{
    public class DataService : ISprint5Task2V20
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv");
            string[] lines = new string[matrix.GetLength(0)];

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                int[] row = new int[matrix.GetLength(1)];
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    row[j] = matrix[i, j] > 0 ? 1 : 0;
                }

                lines[i] = string.Join(";", row);
            }

            File.WriteAllLines(path, lines);
            return path;
        }
    }
}