using Tyuiu.BochantsevAV.Sprint6.Task0.V11.Lib;
namespace Tyuiu.BochantsevAV.Sprint6.Task0.V11.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            double actual = ds.Calculate(2);
            double expected = 18.4;

            Assert.AreEqual(expected, actual, 0.001);
        }
    }
}
