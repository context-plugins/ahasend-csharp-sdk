using Ahasend.Servers;

namespace Ahasend;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultAhaSendEmailApiOptions DefaultAhaSendEmailApi { get; set; } = new();
}
