using Tyuiu.KvashninKA.Sprint6.Task2.V11.Lib;
namespace Tyuiu.KvashninKA.Sprint6.Task2.V11.Lib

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
            wait[0] = -15.44;
            wait[1] = -13.07;
            wait[2] = -7.41;
            wait[3] = -5.74;
            wait[4] = 0.00;
            wait[5] = -0.16;
            wait[6] = 2.67;
            wait[7] = 5.91;
            wait[8] = 11.57;
            wait[9] = 13.70;
            wait[10] = 14.28;

            double[] res = ds.GetMassFunction(startValue, stopValue);

            CollectionAssert.AreEqual(wait, res);
        }
    }
}