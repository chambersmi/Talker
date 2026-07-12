using System.Windows.Input;
using Talker.Core.Commands;
using Talker.Core.Engine;
using Talker.Core.ParserRequest;
using Talker.Core.Services;
using Talker.Hubs;

namespace Talker
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages();
            builder.Services.AddSignalR();

            // Register Command Services

            // Singletons
            builder.Services.AddSingleton<CommandParser>(); // no state
            builder.Services.AddSingleton<RoomService>();

            // Scopedededes
            builder.Services.AddScoped<CommandRouter>();                                 
            builder.Services.AddScoped<TalkerEngine>();
            
            // Register Commands
            builder.Services.AddScoped<ICommandAction, LookCommand>();
            builder.Services.AddScoped<ICommandAction, GoCommand>();
            builder.Services.AddScoped<ICommandAction, TellCommand>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();
            app.MapHub<TalkerHub>("/talker");

            app.Run();
        }
    }
}
