namespace Tyuiu.SobjaninMI.Sprint5.Practice.Lib
{
    public class DataService
    {
        public string[] AppendAndReadLines(string path, string text)
        {
            File.WriteAllText(path, text);
            File.AppendAllText(path, "7");
            return File.ReadAllLines(path);
        }

        public void WriteBinaryNumbers(string path)
        {
            // using закрывает файл после записи, чтобы его можно было открыть для чтения.
            using BinaryWriter writer = new BinaryWriter(File.Create(path));
            writer.Write(12);
            writer.Write(2.5);
        }
    }
}
