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

    public double Power(double baseNum, double exponent) => Math.Pow(baseNum, exponent);

    public double SquareRoot(double n)
    {
        if (n < 0)
        {
            throw new FaultException("Cannot compute square root of a negative number.");
        }
        return Math.Sqrt(n);
    }
}
