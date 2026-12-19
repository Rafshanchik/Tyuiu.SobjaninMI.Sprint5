using Tyuiu.SobjaninMI.Sprint5.Task2.V20.Lib;

namespace Tyuiu.SobjaninMI.Sprint5.Task2.V20.Test
{
    [TestClass]
    [DoNotParallelize]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void SavesMatrixRowsAndReplacesPreviousFile()
        {
            DataService ds = new DataService();
            int[,] matrix =
            {
                { 5, -5, -1 },
                { -4, 2, -4 },
                { -7, 1, 4 }
            };

            string path = ds.SaveToFileTextData(matrix);

            Assert.AreEqual(Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv"), path);
            CollectionAssert.AreEqual(
                new[] { "1;0;0", "0;1;0", "0;1;1" },
                File.ReadAllLines(path));

            matrix[0, 0] = 0;
            ds.SaveToFileTextData(matrix);

            CollectionAssert.AreEqual(
                new[] { "0;0;0", "0;1;0", "0;1;1" },
                File.ReadAllLines(path));
        }
    }
}