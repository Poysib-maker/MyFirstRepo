using ConsoleApp4;

namespace CalculatorApp.Tests
{
    [TestFixture]
    public class CalculatorTests
    {
        [Test]
        public void TestSum_AddTwoPositiveNumbers_GetCorrectSum()
        {
            // Arrange
            var calculator = new Calculator(2, 3);

            // Act
            var sum = calculator.Sum();

            // Assert
            Assert.AreEqual(5, sum);
        }

        [Test]
        public void TestDifference_SubtractSecondFromFirst_GetCorrectDifference()
        {
            var calculator = new Calculator(10, 5);

            var difference = calculator.Difference();

            Assert.AreEqual(5, difference);
        }

        [Test]
        public void TestProduct_MultiplyTwoNumbers_GetCorrectProduct()
        {
            var calculator = new Calculator(4, 5);

            var product = calculator.Product();

            Assert.AreEqual(20, product);
        }

        [Test]
        public void TestQuotient_DivideNonZeroNumbers_GetCorrectQuotient()
        {
            var calculator = new Calculator(10, 2);

            var quotient = calculator.Quotient();

            Assert.AreEqual(5, quotient);
        }

        [Test]
        public void TestQuotient_DivideByZero_ThrowDivideByZeroException()
        {
            var calculator = new Calculator(10, 0);

            Assert.Throws<DivideByZeroException>(() => calculator.Quotient());
        }
    }
}