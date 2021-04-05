using System;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using ReactAPI.Models;
using ReactAPI.Services;

namespace ReactAPI {
    public class Startup {
        
        public Startup(IConfiguration conf) {
            this.conf = conf;
        }

        //TODO add CORS (https://code-maze.com/enabling-cors-in-asp-net-core/#whatissameorigin)
        private IConfiguration conf { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services) {
            services.AddControllersWithViews();

            services.AddAuthentication(o => {
                    o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(o => {
                    o.TokenValidationParameters = new TokenValidationParameters {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = "https://localhost:5001",
                        ValidAudience = "https://localhost:5001",
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(conf.GetValue<string>("secretKey")))
                    };
                });

            services.AddTransient<ITokenService, TokenService>();
            services.AddTransient<UserService>();
            services.AddTransient<TransactionService>();
            services.AddTransient<PortfolioService>();
            services.AddTransient<FavoriteCryptoService>();
            services.AddTransient<CryptoService>();
            services.AddTransient<HistoryPriceService>();

            /*services.AddDbContext<CryptoDbContext>(options =>
                options.UseSqlServer(conf.GetConnectionString("ProdConnection")));*/

            if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Production")
            {
                services.AddDbContext<CryptoDbContext>(options =>
                    options.UseSqlServer(conf.GetConnectionString("ProdConnection")));
            }
            else
            {
                services.AddDbContext<CryptoDbContext>(options =>
                    options.UseSqlServer(conf.GetConnectionString("DevConnection")));
            }
            
            services.AddMemoryCache();

            // In production, the React files will be served from this directory
            //services.AddSpaStaticFiles(configuration => { configuration.RootPath = "ClientApp/build"; });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env) {
            if (env.IsDevelopment()) {
                app.UseDeveloperExceptionPage();
            }
            else {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            //app.UseStaticFiles();
            //app.UseSpaStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();
            
            app.UseEndpoints(endpoints => {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller}/{action=Index}/{id?}");
            });
        }
    }
}