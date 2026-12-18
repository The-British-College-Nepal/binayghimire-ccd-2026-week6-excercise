using CoreWCF;
using ServiceCalc;
using Xunit;

namespace ServiceCalc.Tests;

public class Step1ContractTests
{
    private readonly Service1 _service = new();

    [Fact]
    public void BasicArithmeticWorks()
    {
        Assert.Equal(10, _service.Add(6, 4));
        Assert.Equal(2, _service.Subtract(6, 4));
        Assert.Equal(24, _service.Multiply(6, 4));
        Assert.Equal(1.5, _service.Divide(6, 4));
    }

    [Fact]
    public void PowerComputesExponentCorrectly()
    {
        Assert.Equal(8, _service.Power(2, 3));
        Assert.Equal(1, _service.Power(5, 0));
    }

    [Fact]
    public void SquareRootComputesValidInput()
    {
        Assert.Equal(5, _service.SquareRoot(25));
        Assert.Equal(0, _service.SquareRoot(0));
    }

    [Fact]
    public void SquareRootThrowsFaultExceptionOnNegativeInput()
    {
        Assert.Throws<FaultException>(() => _service.SquareRoot(-9));
    }
}
