namespace Day04.Tests;

public class ExampleTests
{
    [Fact]
    public void Multiplication_ReturnsExpectedTotal()
    {
        decimal price = 50m; // Arrange
        int quantity = 3;
        decimal result = price * quantity; // Act
        Assert.Equal(150m, result); // Assert
    }
}
