using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using PowerCalc;

namespace PowerCalcAndTest
{
    [TestClass]
    public class PowerCalculatorTests 
    {
        [TestMethod]
        public void TestPositiveExponent()
        {
            var calc = new CalculatePower();
            double result = calc.Power(Convert.ToDouble(2), Convert.ToDouble(3));
            Assert.AreEqual(8, result);
        }
        
        [TestMethod]
        public void TestZeroExponent()
        {
            var calc = new CalculatePower();
            double result = calc.Power(Convert.ToDouble(5), Convert.ToDouble(0));
            Assert.AreEqual(1, result);
        }
        [TestMethod]
        public void TestNegativeExponent()
        {
            var calc = new CalculatePower();
            double result = calc.Power(Convert.ToDouble(2), Convert.ToDouble(-2));
            Assert.AreEqual(0.25, result);
        }
        [TestMethod]
        public void TestZeroBasePositiveExponent()
        {
            var calc = new CalculatePower();
            double result = calc.Power(Convert.ToDouble(0), Convert.ToDouble(5));
            Assert.AreEqual(0, result);
        }
        [TestMethod]
        public void TestZeroBaseZeroExponent()
        {
            var calc = new CalculatePower();
            double result = calc.Power(Convert.ToDouble(0), Convert.ToDouble(0));
            Assert.AreEqual(1, result);
        }
        [TestMethod]
        public void TestOneBaseAnyExponent()
        {
            var calc = new CalculatePower();
            double result = calc.Power(Convert.ToDouble(1), Convert.ToDouble(100));
            Assert.AreEqual(1, result);
        }
        [TestMethod]
        public void TestNegativeBaseEvenExponent()
        {
            var calc = new CalculatePower();
            double result = calc.Power(Convert.ToDouble(-3), Convert.ToDouble(4));
            Assert.AreEqual(81, result);
        }
        [TestMethod]
        public void TestNegativeBaseOddExponent()
        {
            var calc = new CalculatePower();
            double result = calc.Power(Convert.ToDouble(-2), Convert.ToDouble(3));
            Assert.AreEqual(-8, result);
        }
        [TestMethod]
        public void TestNegativeBaseNegativeExponent()
        {
            var calc = new CalculatePower();
            double result = calc.Power(Convert.ToDouble(-2), Convert.ToDouble(-2));
            Assert.AreEqual(0.25, result);
        }
    }
}
