using Talker.Core.Commands;
using Talker.Core.Commands.Utilities;

namespace Talker.Extensions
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
            services.AddScoped<ICommandAction, LookCommand>();
            services.AddScoped<ICommandAction, GoCommand>();
            services.AddScoped<ICommandAction, TellCommand>();
            services.AddScoped<ICommandAction, WhoCommand>();
            services.AddScoped<ICommandAction, StatsCommand>();

            return services;
        }
    }
}
