using GameLib.Repositories;
using GameLib.Services;

namespace GameLib
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddCors(o => o.AddPolicy("CorsPolicy", builder =>
            {
                builder.AllowAnyHeader()
                       .AllowAnyMethod()
                       .AllowAnyOrigin();
            }));

            // Add services to the container.
            builder.Services.AddControllers();

            builder.Services.AddSingleton<GamingDeviceRepository>();
            builder.Services.AddScoped<DeviceService>();

            builder.Services.AddSingleton<GameRepository>();
            builder.Services.AddScoped<GameService>();

            builder.Services.AddScoped<HomeStatService>();

            var app = builder.Build();


            // Configure the HTTP request pipeline.

            app.UseAuthorization();

            app.UseCors("CorsPolicy");


            app.MapControllers();

            app.Run();
        }
    }
}
