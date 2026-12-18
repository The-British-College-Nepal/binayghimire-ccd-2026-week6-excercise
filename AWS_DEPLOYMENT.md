# Week 6 AWS Elastic Beanstalk Deployment Evidence

Fill out every field below after deploying `ServiceCalc` to **AWS Elastic Beanstalk (.NET 8 on Amazon Linux 2023)** and terminating the environment.

- **Student Name:** Binay Ghimire
- **Student ID:** c7576087
- **AWS Region:** ap-southeast-2
- **Elastic Beanstalk URL:** http://binay-wcf-week6.eba-dpb3cx2m.ap-southeast-2.elasticbeanstalk.com
- **WSDL Endpoint Tested:** http://binay-wcf-week6.eba-dpb3cx2m.ap-southeast-2.elasticbeanstalk.com/Service1.svc?wsdl
- **Cleanup Confirmed (EB Environment Terminated):** Yes

## Deployment summary

- Application: `wcf-calc-week6`, environment: `binay-wcf-week6` (SingleInstance, `t3.micro`)
- Platform: .NET 8 running on 64bit Amazon Linux 2023 (solution stack `64bit Amazon Linux 2023 v3.13.3 running .NET 8`)
- Package: `servicecalc-eb.zip` built with `dotnet publish -c Release`, with `Procfile` and `ServiceCalc.dll` at the top level of the zip
- Health reached **Ready / Green**, then the environment was terminated, the application deleted, and the S3 bundle removed

## Reflection & Observations

1. **Health checks via `wwwroot/default.html`:** In `ServiceCalc/Program.cs`, `UseDefaultFiles` and `UseStaticFiles` serve `wwwroot/default.html` for a request to `/` with HTTP 200 OK. Elastic Beanstalk health checks poll that path; a 200 response marks the instance healthy (environment went Green), whereas a non-200 would mark it unhealthy and trigger replacement or a failed deployment. This is why the environment only became healthy once the app was actually serving.
2. **Live `ClientCalc` output against the AWS URL:** Calling `http://binay-wcf-week6.eba-dpb3cx2m.ap-southeast-2.elasticbeanstalk.com/Service1.svc` with inputs 9 and 2 returned: `Add(9, 2) = 11`, `Subtract(9, 2) = 7`, `Multiply(9, 2) = 18`, `Divide(9, 2) = 4.5`, `Power(9, 2) = 81`, `SquareRoot(9) = 3`. The WSDL at `/Service1.svc?wsdl` listed all six operations: Add, Subtract, Multiply, Divide, Power, SquareRoot.
3. **.NET 8 + CoreWCF vs legacy .NET Framework 4.8:** .NET 8 with CoreWCF is cross-platform — I built, tested and published on macOS using the `dotnet` CLI (no Visual Studio, no IIS, no Windows), and the same SOAP contract (`BasicHttpBinding` to `/Service1.svc`) ran unchanged on Linux in Elastic Beanstalk via Kestrel and the `Procfile`. Legacy .NET Framework 4.8 WCF only runs on Windows with Visual Studio/IIS hosting, so this macOS-to-Linux PaaS workflow would not be possible with it. The SOAP contract stays recognisably WCF; the runtime and hosting model are what changed.
4. **Packaging/deployment issues and resolutions:** (a) `dotnet` was not on the PATH on this Mac, so I exported `~/.dotnet` before building. (b) `dotnet publish` first failed with error MSB3094 because the project path contains an apostrophe (`TBC'/Level 6/...`), which breaks an MSBuild publish copy step; copying the sources to a plain temporary path (no quotes or spaces), publishing there, and zipping the `publish` contents resolved it — the published build was also dry-run locally (HTTP 200 + WSDL) before upload. (c) My first terminate CLI attempt failed because `--terminate-resources` is a flag with no value; re-running it correctly moved the environment to Terminating and then Terminated. (d) The pinned `CoreWCF.Primitives 1.6.0` package produces NU190x vulnerability warnings during restore; these are warnings only and the build/deploy succeeded.
5. **Why terminate after testing:** Elastic Beanstalk provisions real AWS resources (here a single EC2 `t3.micro` instance) that are billed by the hour even when idle, so leaving a test environment running wastes money and Free Tier hours. Terminating the environment and deleting the application removes the running instance, stops charges, and removes an unused public endpoint — good cost and security hygiene.
