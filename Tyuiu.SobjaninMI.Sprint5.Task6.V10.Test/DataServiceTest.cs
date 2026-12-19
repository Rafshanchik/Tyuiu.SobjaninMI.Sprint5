using Tyuiu.SobjaninMI.Sprint5.Task6.V10.Lib;

namespace Tyuiu.SobjaninMI.Sprint5.Task6.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CountsFourLetterWordsAcrossPunctuationAndLineBreaks()
        {
            string path = Path.GetTempFileName();
            const string source = "река, дом.\nморе  книга\tлуна";

            try
            {
                File.WriteAllText(path, source);
                DataService ds = new DataService();
                Assert.AreEqual(3, ds.LoadFromDataFile(path));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
