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
}
