using Ahasend.Core.Models;

namespace Ahasend.Servers;

public class DefaultAhaSendEmailApiOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(() => new UrlTemplate(Production.BaseUrl, path, []));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://api.ahasend.com/v1";
    }
}
