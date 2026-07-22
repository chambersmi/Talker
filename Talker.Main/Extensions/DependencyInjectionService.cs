using Talker.Core.Commands;
using Talker.Core.Commands.Utilities;

namespace Talker.Main.Extensions
{
    /// <summary>
    /// This class is going to grow very large when registering all commands
    /// so I put it into its own service class.
    /// </summary>
    public static class DependencyInjectionService
    {
        public static IServiceCollection RegisterCommandServices(this IServiceCollection services)
        {
            // Register Commands
            services.AddSingleton<ICommandAction, LookCommand>();
            services.AddSingleton<ICommandAction, GoCommand>();
            services.AddSingleton<ICommandAction, TellCommand>();
            services.AddSingleton<ICommandAction, WhoCommand>();
            services.AddSingleton<ICommandAction, StatsCommand>();
            services.AddSingleton<ICommandAction, DescriptionCommand>();
            services.AddSingleton<ICommandAction, AFKCommand>();

            return services;
        }
    }
}
