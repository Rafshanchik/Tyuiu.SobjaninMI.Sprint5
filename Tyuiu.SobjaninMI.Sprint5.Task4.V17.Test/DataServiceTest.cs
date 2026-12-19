using Tyuiu.SobjaninMI.Sprint5.Task4.V17.Lib;

namespace Tyuiu.SobjaninMI.Sprint5.Task4.V17.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ReadsDecimalWithPointOrComma()
        {
            string path = Path.GetTempFileName();
            const string source = " -1,5\r\n";

            try
            {
                File.WriteAllText(path, source);
                DataService ds = new DataService();
                Assert.AreEqual(1.82, ds.LoadFromDataFile(path), 0.000001);

                File.WriteAllText(path, "-1.5");
                Assert.AreEqual(1.82, ds.LoadFromDataFile(path), 0.000001);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
