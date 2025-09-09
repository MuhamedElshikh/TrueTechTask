
using System.Text;
using Domain.Contracts;
using Domain.Models.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Presistence;
using Presistence.Data;
using Presistence.Identity;
using Presistence.Repositories;
using Services;
using ServicesAbstractions;
using Shared;
using StackExchange.Redis;
using TrueTechTask.Middlewares;

namespace TrueTechTask
    {
    public class Program
        {
        public static async Task Main(string[] args)
            {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<TrueTechIdentity>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection")));
            builder.Services.AddDbContext<TrueTechTaskDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddIdentity<AppUser, AppRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequireDigit = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;
            })
            .AddEntityFrameworkStores<TrueTechIdentity>()
            .AddDefaultTokenProviders();
            builder.Services.AddScoped<IDbInitialzer, DbInitialzer>();
            builder.Services.AddScoped<IServiceManager, ServiceManager>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<ICartRepository, CartRepository>();
            //builder.Services.AddScoped<ICacheRepository, CacheRepository>();
            builder.Services.AddScoped<IAttachementServises, AttachementServises>();
            // Configure JWT options
            builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("JwtOptions"));
            var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: MyAllowSpecificOrigins,
                                  builder =>
                                  {
                                      builder.WithOrigins("https://localhost:4200") // ?? Add your Angular app's origin
                                             .AllowAnyHeader().AllowAnyOrigin()
                                             .AllowAnyMethod();
                                  });
            });

            // Add JWT Bearer Authentication
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                var jwtOptions = builder.Configuration.GetSection("JwtOptions").Get<JwtOptions>();
                if (jwtOptions != null)
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtOptions.Issuer,
                        ValidAudience = jwtOptions.Audience,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey))
                    };
                }
            });
            builder.Services.AddSingleton<IConnectionMultiplexer>((serviceProvider) =>
            {
                return ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("Redis")!);
            });

            builder.Services.AddAutoMapper(cfg =>
            {
                cfg.AddMaps(typeof(ServiceAssemplyReference).Assembly);
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if ( app.Environment.IsDevelopment() )
                {
                app.UseSwagger();
                app.UseSwaggerUI();

                }
            app.UseStaticFiles();
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseCors(MyAllowSpecificOrigins);

            app.UseAuthentication();

            app.UseAuthorization();
            app.MapControllers();
            app.UseMiddleware<GlobalErrorHandlingMiddleware>();

            using ( var scope = app.Services.CreateScope() )
                {
                var initializer = scope.ServiceProvider.GetRequiredService<IDbInitialzer>();
                await initializer.InitialzeAsync();
                await initializer.InitialzeIdentityAsync();
                }


            app.Run();
            }
        }
    }
