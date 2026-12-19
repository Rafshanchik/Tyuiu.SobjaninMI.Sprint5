using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.SobjaninMI.Sprint5.Task3.V21.Lib
{
    public class DataService : ISprint5Task3V21
    {
        public string SaveToFileTextData(int x)
        {
            double square = (double)x * x;
            double result = Math.Round((square + 1) / Math.Sqrt(4 * square - 3), 3);
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask3.bin");

            using (BinaryWriter writer = new BinaryWriter(File.Create(path)))
            {
                writer.Write(result);
            }

            return path;
        }
    }
}
