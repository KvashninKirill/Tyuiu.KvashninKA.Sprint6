using Tyuiu.KvashninKA.Sprint6.Task4.V22.Lib;
namespace Tyuiu.KvashninKA.Sprint6.Task4.V22.Lib

{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;

            double[] wait = new double[11];
            wait[0] = 8.04;
            wait[1] = 6.68;
            wait[2] = 4.84;
            wait[3] = 1.76;
            wait[4] = 0.45;
            wait[5] = 0.50;
            wait[6] = -0.87;
            wait[7] = -2.42;
            wait[8] = -3.88;
            wait[9] = -6.83;
            wait[10] = -8.88;

            double[] res = ds.GetMassFunction(startValue, stopValue);

            CollectionAssert.AreEqual(wait, res);
        }
    }
}