using CoreWCF;

namespace ServiceCalc;

public class Service1 : IService1
{
    public double Add(double n1, double n2) => n1 + n2;

    public double Subtract(double n1, double n2) => n1 - n2;

    public double Multiply(double n1, double n2) => n1 * n2;

    public double Divide(double n1, double n2)
    {
        if (n2 == 0)
        {
            throw new FaultException("Cannot divide by zero.");
        }
        return n1 / n2;
    }

    public double Power(double baseNum, double exponent)
    {
        // TODO (Step 1): Return baseNum raised to exponent using Math.Pow(baseNum, exponent)
        throw new NotImplementedException("Implement Power(baseNum, exponent)");
    }

    public double SquareRoot(double n)
    {
        // TODO (Step 1): If n < 0, throw new FaultException("Cannot compute square root of a negative number.");
        // Otherwise return Math.Sqrt(n)
        throw new NotImplementedException("Implement SquareRoot(n)");
    }
}
