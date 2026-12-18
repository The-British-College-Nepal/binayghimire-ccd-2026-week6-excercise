using System.ServiceModel;

namespace ClientCalc;

[ServiceContract(Namespace = "http://tempuri.org/")]
public interface IService1
{
    [OperationContract]
    double Add(double n1, double n2);

    [OperationContract]
    double Subtract(double n1, double n2);

    [OperationContract]
    double Multiply(double n1, double n2);

    [OperationContract]
    double Divide(double n1, double n2);

    [OperationContract]
    double Power(double baseNum, double exponent);

    [OperationContract]
    double SquareRoot(double n);
}
