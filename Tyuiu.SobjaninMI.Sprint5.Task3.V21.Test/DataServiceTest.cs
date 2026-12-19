using Tyuiu.SobjaninMI.Sprint5.Task3.V21.Lib;

namespace Tyuiu.SobjaninMI.Sprint5.Task3.V21.Test
{
    [TestClass]
    [DoNotParallelize]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void SavesRoundedDoubleAndReplacesPreviousFile()
        {
            DataService ds = new DataService();
            string expectedPath = Path.Combine(Path.GetTempPath(), "OutPutFileTask3.bin");

            ds.SaveToFileTextData(1);
            string path = ds.SaveToFileTextData(3);

            Assert.AreEqual(expectedPath, path);
            using BinaryReader reader = new BinaryReader(File.OpenRead(path));
            Assert.AreEqual(sizeof(double), reader.BaseStream.Length);
            Assert.AreEqual(1.741, reader.ReadDouble(), 0.000001);
        }
    }
}
