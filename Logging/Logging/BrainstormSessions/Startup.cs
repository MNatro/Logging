using System;
using System.Linq;
using System.Threading.Tasks;
using BrainstormSessions.Core.Interfaces;
using BrainstormSessions.Core.Model;
using BrainstormSessions.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BrainstormSessions
{
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<AppDbContext>(
                optionsBuilder => optionsBuilder.UseInMemoryDatabase("InMemoryDb"));

            services.AddControllersWithViews();

            services.AddScoped<IBrainstormSessionRepository,
                EFStormSessionRepository>();
                
            services.AddScoped<BrainstormSessions.Services.ILoggingDemoService,
                BrainstormSessions.Services.LoggingDemoService>();
        }

        public void Configure(IApplicationBuilder app,
            IWebHostEnvironment env,
            IServiceProvider serviceProvider,
            ILogger<Startup> logger)
        {
            logger.LogInformation("Configuring BrainstormSessions application in {Environment} environment", env.EnvironmentName);
            
            if (env.IsDevelopment())
            {
                logger.LogDebug("Development environment detected, initializing database");
                
                var repository = serviceProvider.GetRequiredService<IBrainstormSessionRepository>();

                try
                {
                    InitializeDatabaseAsync(repository, logger).Wait();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to initialize database");
                    throw;
                }
            }

            app.UseStaticFiles();
            logger.LogDebug("Static files middleware configured");

            app.UseRouting();
            logger.LogDebug("Routing middleware configured");

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
            
            logger.LogInformation("BrainstormSessions application configuration completed successfully");
        }

        public async Task InitializeDatabaseAsync(IBrainstormSessionRepository repo, ILogger<Startup> logger)
        {
            logger.LogDebug("Initializing database with test data");
            
            try
            {
                var sessionList = await repo.ListAsync();
                if (!sessionList.Any())
                {
                    logger.LogInformation("Database is empty, adding test session");
                    await repo.AddAsync(GetTestSession());
                    logger.LogInformation("Test session added successfully");
                }
                else
                {
                    logger.LogDebug("Database already contains {SessionCount} sessions", sessionList.Count);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred during database initialization");
                throw;
            }
        }

        public static BrainstormSession GetTestSession()
        {
            var session = new BrainstormSession()
            {
                Name = "Test Session 1",
                DateCreated = new DateTime(2016, 8, 1)
            };
            var idea = new Idea()
            {
                DateCreated = new DateTime(2016, 8, 1),
                Description = "Totally awesome idea",
                Name = "Awesome idea"
            };
            session.AddIdea(idea);
            return session;
        }
    }
}
