using Tyuiu.KvashninKA.Sprint6.Task5.V17.Lib;
namespace Tyuiu.KvashninKA.Sprint6.Task5.V17.Lib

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
                    "-12.3456",
                    "5.678",
                    "-0.1234",
                    "0",
                    "-7"
                });

                DataService ds = new DataService();
                double[] wait = new double[] { -12.346, -0.123, -7 };
                double[] res = ds.LoadFromDataFile(tempPath);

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