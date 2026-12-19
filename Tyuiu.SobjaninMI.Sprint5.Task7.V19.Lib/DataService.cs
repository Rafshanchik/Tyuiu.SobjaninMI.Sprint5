using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.SobjaninMI.Sprint5.Task7.V19.Lib
{
    public class DataService : ISprint5Task7V19
    {
        public string LoadDataAndSave(string path)
        {
            string text = File.ReadAllText(path);
            string result = text.Replace("сс", string.Empty, StringComparison.OrdinalIgnoreCase);
            string outputPath = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V19.txt");

            File.WriteAllText(outputPath, result);
            return outputPath;
        }
    }
}
