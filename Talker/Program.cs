using System.Windows.Input;
using Talker.Core.Commands;
using Talker.Core.Engine;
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
            builder.Services.AddScoped<CommandSender>();
            builder.Services.AddScoped<ITalkerCommand, LookCommand>();
            builder.Services.AddSingleton<TalkerEngine>();
                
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
