using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.KushnarenkoMA.Sprint6.Task0.V0.Lib;


namespace Tyuiu.KushnarenkoMA.Sprint6.Task0.V0.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(3);
            double wait = 3.111;
            Assert.AreEqual(res, wait);
        }
    }
}
