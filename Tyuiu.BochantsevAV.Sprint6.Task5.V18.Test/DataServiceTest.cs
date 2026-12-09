using Tyuiu.BochantsevAV.Sprint6.Task5.V18.Lib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
namespace Tyuiu.BochantsevAV.Sprint6.Task5.V18.Test

{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

           
            string path = @"C:\Users\bocha\Downloads\InPutDataFileTask5V18.txt";

            double[] wait = new double[]
            {
                -14.32, -7.84, 12.89, -1.57, -3.64,
                -13.26, -8.91, -17.77, 13.83, 12.76,
                8.86, -1.49
            };

            double[] res = ds.LoadFromDataFile(path);
            CollectionAssert.AreEqual(wait, res);
        }
        
    }
}
