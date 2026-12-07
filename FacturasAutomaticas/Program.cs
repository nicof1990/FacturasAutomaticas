using FacturasAutomaticas.Interfaces;
using FacturasAutomaticas.Services;
using FacturasAutomaticas.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.Negotiate;

namespace FacturasAutomaticas
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            //builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme)
            //    .AddNegotiate();

            //builder.Services.AddAuthorization(options =>
            //{
            //    // By default, all incoming requests will be authorized according to the default policy.
            //    options.FallbackPolicy = options.DefaultPolicy;
            //});

            builder.Services.AddScoped<
                IInvoiceService,
                InvoiceService>();

            builder.Services.AddScoped<
                IARCAService,
                ARCAService>();

            builder.Services.AddScoped<
                IARCAAuthService,
                ARCAAuthService>();

            builder.Configuration.AddEnvironmentVariables();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy(
                    "ReactPolicy",
                    policy =>
                    {
                        policy
                            .WithOrigins(
                                "http://localhost:5173"
                            )
                            .AllowAnyHeader()
                            .AllowAnyMethod();
                    });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            //app.UseAuthorization();

            app.UseCors("ReactPolicy");

            app.UseDefaultFiles();
            app.UseStaticFiles();

            app.MapControllers();

            app.MapFallbackToFile("index.html");

            app.Run();
        }
    }
}
