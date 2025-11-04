using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Quala.Domain.Common;
using Quala.Domain.Interface;
using Quala.Domain.Interface.IRepository;
using Quala.Domain.Interface.UnitOfWork;
using Quala.Domain.Services;
using Quala.Infraestructure.Repository;
using Quala.Infraestructure.UnitOfWork;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace Quala.Sucursales.Extensions
{
    public static class ExtensionApplication
    {

        public static void ServiceApplicationDependency(this IServiceCollection Services,IConfiguration Configuration)
        {


            #region SCOPED
            Services.AddScoped<IDbConnection>(sp => new SqlConnection(Configuration.GetConnectionString("DefaultConnection")));
            Services.AddScoped<IUnitOfWork>(sp =>new UnitOfWork(Configuration.GetConnectionString("DefaultConnection") ?? string.Empty));

            Services.AddScoped<IBranchRepository, SucursalRepository>();
            Services.AddScoped<IUserRepository, UserRepository>();
            Services.AddScoped<IDashboardInitialRepository, DashboardInitialRepository>();
            Services.AddScoped<IMoneyRepository, MoneyRepository>();
            #endregion

            #region TRANSIENT
            Services.AddTransient<IBranch, SucursalService>();
            Services.AddTransient<IUser, UserService>();
            Services.AddTransient<IDashboardInitial, DashboardInitialService>();
            Services.AddTransient<IMoney, MoneyService>();
            #endregion
        }

        public static void AddJwtApplication(this IServiceCollection service, IConfiguration configuration)
        {

            service.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Key"] ?? string.Empty)),
                    ValidateIssuerSigningKey = true,
                    ValidateAudience = false
                };
            });

        }

        public static void AddCorsApplication(this IServiceCollection service)
        {
            service.AddCors(options =>
            {
                options.AddPolicy("Dev", app =>
                {
                    app.WithOrigins("http://localhost:4200")
                       .AllowAnyMethod()
                       .AllowAnyHeader().
                       AllowCredentials();
                });
            });
        }

    }
}
