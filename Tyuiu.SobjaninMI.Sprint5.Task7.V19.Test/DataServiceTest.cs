using Tyuiu.SobjaninMI.Sprint5.Task7.V19.Lib;

namespace Tyuiu.SobjaninMI.Sprint5.Task7.V19.Test
{
    [TestClass]
    [DoNotParallelize]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void RemovesPairsOfLowercaseCyrillicLetters()
        {
            string path = Path.GetTempFileName();
            const string source = "касса\nссс cc СС";

            try
            {
                File.WriteAllText(path, source);
                DataService ds = new DataService();
                string resultPath = ds.LoadDataAndSave(path);

                Assert.AreEqual(Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V19.txt"), resultPath);
                Assert.AreEqual("каа\nс cc СС", File.ReadAllText(resultPath));
                Assert.AreEqual(source, File.ReadAllText(path));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
