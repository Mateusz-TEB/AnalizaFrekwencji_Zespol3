using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Matematyka.Core;
namespace Matematyka.Tests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
            var testJan = new test_jan();
            var result = testJan.CzyJestParzysta(4);
            Assert.IsTrue(result);
        }
    }
}
