// Inside BuildingBlocks project
namespace BuildingBlocks.Common;

public static class EnvInitializer
{
    public static void LoadEnv()
    {
        // Traverse up to solution root if running inside local bin folders
        DotNetEnv.Env.TraversePath().Load();
    }
}