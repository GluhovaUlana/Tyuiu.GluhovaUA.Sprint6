using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.GluhovaUA.Sprint6.Task0.V19.Lib;
namespace Tyuiu.GluhovaUA.Sprint6.Task0.V19.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(3);
            double wait = -1;
            Assert.AreEqual(wait,res);
        }
    }
}

