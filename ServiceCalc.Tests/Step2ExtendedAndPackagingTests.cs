using CoreWCF;
using ServiceCalc;
using Xunit;

namespace ServiceCalc.Tests;

public class Step2ExtendedAndPackagingTests
{
    private readonly Service1 _service = new();

    [Fact]
    public void DivideByZeroThrowsFaultException()
    {
        Assert.Throws<FaultException>(() => _service.Divide(10, 0));
    }

    [Fact]
    public void ElasticBeanstalkPackagingFilesExist()
    {
        var repoRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
        Assert.True(File.Exists(Path.Combine(repoRoot, "ServiceCalc", "Procfile")), "ServiceCalc/Procfile must exist");
        Assert.True(File.Exists(Path.Combine(repoRoot, "ServiceCalc", "wwwroot", "default.html")), "ServiceCalc/wwwroot/default.html must exist");
    }
}
