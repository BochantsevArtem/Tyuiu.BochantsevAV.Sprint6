using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.BochantsevAV.Sprint6.Task1.V11.Lib;
namespace Tyuiu.BochantsevAV.Sprint6.Task1.V11.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            double[] res = ds.GetMassFunction(-5, 5);

            double[] wait =
            {
                -15.40,
                -13.31,
                -11.36,
                -8.00,
                -2.62,
                1.83,
                4.49,
                6.78,
                10.58,
                17.38,
                23.76
            };

            Assert.AreEqual(wait.Length, res.Length);

            for (int i = 0; i < wait.Length; i++)
            {
                Assert.AreEqual(wait[i], res[i], 0.01);
            }
        }
    }
}
