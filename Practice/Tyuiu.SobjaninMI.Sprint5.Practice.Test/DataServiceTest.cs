using Tyuiu.SobjaninMI.Sprint5.Practice.Lib;

namespace Tyuiu.SobjaninMI.Sprint5.Practice.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        [DataRow("4\n-2", 2, "-27")]
        [DataRow("4/n-2", 1, "4/n-27")]
        [DataRow(@"4\n-2", 1, @"4\n-27")]
        public void CountsLinesAndChecksTheLastLine(string text, int expectedCount, string expectedLastLine)
        {
            string path = Path.GetTempFileName();
            try
            {
                DataService ds = new DataService();
                string[] lines = ds.AppendAndReadLines(path, text);

                Assert.AreEqual(expectedCount, lines.Length);
                Assert.AreEqual(expectedLastLine, lines[lines.Length - 1]);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void ReadsBinaryNumbersInWriteOrder()
        {
            string path = Path.GetTempFileName();
            try
            {
                DataService ds = new DataService();
                ds.WriteBinaryNumbers(path);

                using BinaryReader reader = new BinaryReader(File.OpenRead(path));
                Assert.AreEqual(12L, reader.BaseStream.Length);
                Assert.AreEqual(12, reader.ReadInt32());
                Assert.AreEqual(2.5, reader.ReadDouble());
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
