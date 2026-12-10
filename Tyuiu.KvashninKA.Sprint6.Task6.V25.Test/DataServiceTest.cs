using Tyuiu.KvashninKA.Sprint6.Task6.V25.Lib;
namespace Tyuiu.KvashninKA.Sprint6.Task6.V25.Lib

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
                File.WriteAllText(tempPath, "Hello world test data Example box");

                DataService ds = new DataService();
                string wait = "Hello test Example";
                string res = ds.CollectTextFromFile(tempPath);

                Assert.AreEqual(wait, res);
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