using Tyuiu.KvashninKA.Sprint6.Task0.V1.Lib;
namespace Tyuiu.KvashninKA.Sprint6.Task0.V1.Lib

{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();
            int x = 3;
            double wait = 0.103;
            double res = ds.Calculate(x);
            Assert.AreEqual(wait, res);
        }
    }
}
