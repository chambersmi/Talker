using System.Windows.Input;
using Talker.Core.Commands;
using Talker.Core.Commands.Utilities;
using Talker.Core.Engine;
using Talker.Core.ParserRequest;
using Talker.Core.Services;
using Talker.Hubs;
using Talker.Extensions;
using System.Text.Json.Serialization;

namespace Talker
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages();

            // Adding Enum converter to read as strings, not ints
            builder.Services.AddSignalR()
                .AddJsonProtocol(options =>
                {
                    options.PayloadSerializerOptions.Converters.Add(
                        new JsonStringEnumConverter());
                });

            // Singletons
            builder.Services.AddSingleton<CommandParser>(); // no state
            builder.Services.AddSingleton<RoomService>();
            builder.Services.AddSingleton<SessionService>();
            builder.Services.AddSingleton<UserService>();
            builder.Services.AddSingleton<ChatService>();
            
            builder.Services.AddSingleton<LoginService>();

            builder.Services.AddSingleton<CommandRouter>();                                 
            builder.Services.AddSingleton<TalkerEngine>();

            // Call method for implementing talker commands
            builder.Services.RegisterCommandServices();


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
