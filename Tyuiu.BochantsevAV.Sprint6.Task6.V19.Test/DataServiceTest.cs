using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.BochantsevAV.Sprint6.Task6.V19.Lib;
namespace Tyuiu.BochantsevAV.Sprint6.Task6.V19.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();

            
            string path = @"C:\Users\bocha\Downloads\InPutDataFileTask6V19.txt";

            string wait = "HqrXl PAlR TwlB AWkgYPxilmC";
            string res = ds.CollectTextFromFile(path);

            Assert.AreEqual(wait, res);
        }
    }
}
