using Ahasend.Core.Models;
using Ahasend.Servers;

namespace Ahasend;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate DefaultAhaSendEmailApi(string path) =>
        _options.DefaultAhaSendEmailApi.Resolve(_environment, path);
}
