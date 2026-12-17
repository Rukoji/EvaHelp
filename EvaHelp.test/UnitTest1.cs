using System.Numerics;
using NUnit.Framework;
using EvaHelp.Services;

namespace EvaHelp.test
{
    [TestFixture]
    public class CombinationCalculatorTests
    {
        private CombinationCalculator _calc;

        [SetUp]
        public void SetUp() => _calc = new CombinationCalculator();

        [TestCase(5, 2, 10)]
        [TestCase(4, 4, 1)]
        [TestCase(6, 0, 1)]
        [TestCase(10, 3, 120)]
        [TestCase(0, 0, 1)]
        public void Calculate_ValidInput_ReturnsExpected(int n, int k, int expected)
        {
            var result = _calc.Calculate(n, k);
            Assert.That(result, Is.EqualTo(new BigInteger(expected)));
        }

        [TestCase(-1, 2)]
        [TestCase(5, -1)]
        [TestCase(2, 5)]
        public void Calculate_InvalidInput_ReturnsZero(int n, int k)
        {
            var result = _calc.Calculate(n, k);
            Assert.That(result, Is.EqualTo(BigInteger.Zero));
        }

        [Test]
        public void Calculate_IsSymmetric()
        {
            Assert.That(_calc.Calculate(10, 3), Is.EqualTo(_calc.Calculate(10, 7)));
        }

        [Test]
        public void Calculate_LargeInput_DoesNotOverflow()
        {
            var result = _calc.Calculate(100, 50);
            Assert.That(result, Is.EqualTo(BigInteger.Parse("100891344545564193334812497256")));
        }
    }
}