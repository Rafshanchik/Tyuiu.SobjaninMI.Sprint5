using Tyuiu.SobjaninMI.Sprint5.Task5.V12.Lib;

namespace Tyuiu.SobjaninMI.Sprint5.Task5.V12.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void SubtractsTheSignedNegativeSum()
        {
            string path = Path.GetTempFileName();
            const string source = "-4, 0; 7\n2\t-3\r\n1.5";

            try
            {
                File.WriteAllText(path, source);
                DataService ds = new DataService();
                Assert.AreEqual(16.0, ds.LoadFromDataFile(path));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
