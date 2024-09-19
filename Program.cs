using Backend.Data;
using Backend.Middlewares;
using Backend.Repositories;
using Backend.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;
namespace Backend
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("GotoStoreDB");
            builder.Services.AddDbContextPool<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    connectionString,
                    sqlServerOptionsAction: sqlOptions =>
                    {
                        sqlOptions.EnableRetryOnFailure(); // Optional: Configuring retries on transient failures
                                                           //sqlOptions.EnableSensitiveDataLogging(); // Optional: Allowing logging of sensitive data

                        // Handling SSL certificate issues - You may need to import the certificate to make this work.
                        //sqlOptions.TrustServerCertificate(true);
                    }
                )
            );

            // Add services to the container.
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddHttpClient();


            builder.Host.UseSerilog((context, configuration) =>
            configuration.ReadFrom.Configuration(context.Configuration));

            // Register custom middleware and logger
            builder.Services.AddTransient<CustomMiddleware>();
            builder.Services.AddSingleton<Serilog.ILogger>(Log.Logger);

            // Register the repository
            builder.Services.AddScoped<IDemoRepository, DemoRepository>();
            builder.Services.AddScoped<IDemoService, DemoService>();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseExceptionHandler(); // Handle exceptions first
            app.UseHttpsRedirection(); // Redirect HTTP to HTTPS early
            app.UseSerilogRequestLogging(); // Log requests early in the pipeline

            app.UseRouting(); // Set up routing

            app.UseCors(policy => policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin()); // Allow CORS after routing but before authorization
            app.UseMiddleware<CustomMiddleware>(); // Custom middleware

            app.MapControllers();

            app.Run();
        }
    }
}
