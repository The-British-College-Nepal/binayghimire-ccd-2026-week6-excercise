using System.ServiceModel;
using ClientCalc;

const string defaultUrl = "http://localhost:5000/Service1.svc";

Console.Write($"Enter service URL (press Enter for {defaultUrl}): ");
var inputUrl = Console.ReadLine()?.Trim();
var serviceUrl = string.IsNullOrEmpty(inputUrl) ? defaultUrl : inputUrl;

Console.Write("Enter value 1: ");
double value1 = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter value 2: ");
double value2 = Convert.ToDouble(Console.ReadLine());

var binding = new BasicHttpBinding();
var endpoint = new EndpointAddress(serviceUrl);
using var factory = new ChannelFactory<IService1>(binding, endpoint);
var client = factory.CreateChannel();

Console.WriteLine();
Console.WriteLine($"Calling {serviceUrl} ...");
Console.WriteLine($"Add({value1}, {value2})      = {client.Add(value1, value2)}");
Console.WriteLine($"Subtract({value1}, {value2}) = {client.Subtract(value1, value2)}");
Console.WriteLine($"Multiply({value1}, {value2}) = {client.Multiply(value1, value2)}");
Console.WriteLine($"Divide({value1}, {value2})   = {client.Divide(value1, value2)}");

Console.WriteLine($"Power({value1}, {value2})      = {client.Power(value1, value2)}");
Console.WriteLine($"SquareRoot({value1})         = {client.SquareRoot(value1)}");

((IClientChannel)client).Close();
