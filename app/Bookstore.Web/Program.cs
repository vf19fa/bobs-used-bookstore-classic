
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container
            builder.Services.AddControllersWithViews();

            // Configure connection strings
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection")
                ?? "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreClassic;MultipleActiveResultSets=true;Integrated Security=SSPI;";

            // Configure app settings
            builder.Services.Configure<Dictionary<string, string>>(options =>
            {
                options["Environment"] = builder.Configuration["Environment"] ?? "Development";
                options["Services/Authentication"] = builder.Configuration["Services/Authentication"] ?? "local";
                options["Services/Database"] = builder.Configuration["Services/Database"] ?? "local";
                options["Services/FileService"] = builder.Configuration["Services/FileService"] ?? "local";
                options["Services/ImageValidationService"] = builder.Configuration["Services/ImageValidationService"] ?? "local";
                options["Services/LoggingService"] = builder.Configuration["Services/LoggingService"] ?? "local";
                options["Authentication/Cognito/LocalClientId"] = builder.Configuration["Authentication/Cognito/LocalClientId"] ?? "";
                options["Authentication/Cognito/AppRunnerClientId"] = builder.Configuration["Authentication/Cognito/AppRunnerClientId"] ?? "";
                options["Authentication/Cognito/MetadataAddress"] = builder.Configuration["Authentication/Cognito/MetadataAddress"] ?? "";
                options["Authentication/Cognito/CognitoDomain"] = builder.Configuration["Authentication/Cognito/CognitoDomain"] ?? "";
                options["Files/BucketName"] = builder.Configuration["Files/BucketName"] ?? "";
                options["Files/CloudFrontDomain"] = builder.Configuration["Files/CloudFrontDomain"] ?? "";
            });

            // Add logging
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            else
            {
                app.UseDeveloperExceptionPage();
            }

            // Global error handling middleware
            app.Use(async (context, next) =>
            {
                try
                {
                    await next();
                }
                catch (Exception ex)
                {
                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "An unhandled exception occurred");
                    throw;
                }
            });

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Register areas, filters, routes, and bundles
            RegisterAreas();
            RegisterGlobalFilters(app.Services);
            RegisterBundles();

            app.Run();
        }

        private static void RegisterAreas()
        {
            // Area registration logic would be handled by ASP.NET Core's area discovery
        }

        private static void RegisterGlobalFilters(IServiceProvider services)
        {
            // Global filters would be registered in ConfigureServices or as attributes
        }

        private static void RegisterBundles()
        {
            // Bundle configuration would be handled by ASP.NET Core's bundling and minification
        }
    }
}
