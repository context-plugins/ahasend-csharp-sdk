namespace Ahasend.Servers;

public enum ServerEnvironment
{
    /// <summary>
    /// Production server
    /// </summary>
    Production,
}

public static class ServerEnvironmentExtensions
{
    extension(ServerEnvironment)
    {
        public static ServerEnvironment Default() => ServerEnvironment.Production;
    }
}
