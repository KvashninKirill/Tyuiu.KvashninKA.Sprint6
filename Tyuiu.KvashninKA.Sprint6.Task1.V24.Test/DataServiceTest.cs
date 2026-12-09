using Tyuiu.KvashninKA.Sprint6.Task1.V24.Lib;
namespace Tyuiu.KvashninKA.Sprint6.Task1.V24.Lib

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
            wait[0] = -0.62;
            wait[1] = -16.79;
            wait[2] = -17.77;
            wait[3] = -6.30;
            wait[4] = -5.04;
            wait[5] = -6.00;
            wait[6] = -7.85;
            wait[7] = -2.43;
            wait[8] = 5.91;
            wait[9] = 4.33;
            wait[10] = -11.82;

            double[] res = ds.GetMassFunction(startValue, stopValue);

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
