using Tyuiu.KvashninKA.Sprint6.Task7.V10.Lib;
namespace Tyuiu.KvashninKA.Sprint6.Task7.V10.Lib

{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            string tempPath = Path.GetTempFileName();
            try
            {
                File.WriteAllLines(tempPath, new string[]
                {
                    "1;2;3",
                    "4;5;6",
                    "7;8;9",
                    "10;11;12",
                    "4;5;10"
                });

                DataService ds = new DataService();
                int[,] wait = new int[,]
                {
                    { 1, 2, 3 },
                    { 4, 5, 6 },
                    { 7, 8, 9 },
                    { 10, 11, 12 },
                    { 4, 0, 0 }
                };

                int[,] res = ds.GetMatrix(tempPath);
                CollectionAssert.AreEqual(wait, res);
            }
            finally
            {
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
            }
        }
    }
}