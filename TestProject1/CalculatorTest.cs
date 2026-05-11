using System.Runtime;

namespace TestProject1;

[TestClass]
public sealed class CalculatorTest
{
    [TestMethod]
    public void Calculator_Add_Returns20For10And10()
    {
      //Arrange
      var calculator = new Calculator();

      //Act
      var result = calculator.Add(10,10);

      //Assert
      Assert.AreEqual(20, result);
    }

    [TestMethod]
    public void Calculator_Divide_Returns10for300And30()
    {
      var calculator = new Calculator();

      var result = calculator.Divide(300,30);

      Assert.AreEqual(10,result);
    }

    [TestMethod]
    public void Calculator_DivideByZero_ThrowsException()
    {
      var calculator = new Calculator();
      Assert.ThrowsExactly<DivideByZeroException>(() => calculator.Divide(10,0));

    }
}
