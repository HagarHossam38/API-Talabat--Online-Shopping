using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Text;
using Talabat.Core.Entities;
using Talabat.Core.Entities.Identity;
using Talabat.Core.Repositories.Interfaces;
using Talabat.Repository.Data;
using Talabat.Repository.Identity;
using Talabat.Repository.Repositories;
using Talabat.Service;
using Talabat_APIs.Errors;
using Talabat_APIs.Extensions;
using Talabat_APIs.Helpers;
using Talabat_APIs.Middlewares;
using Talabat_APIs.Services.Interfaces;


namespace Talabat_APIs
{
    public class Program
    {
        //Entry Point
        public static async Task Main(string[] args)
        {
            var WebApplicationBuilder = WebApplication.CreateBuilder(args);

            #region Configure Services
            // Add services to the container.

            WebApplicationBuilder.Services.AddControllers(); //Register All built in API Services


            //WebApplicationBuilder.Services.AddControllersWithViews(); //Register All built in MVC Services
            //WebApplicationBuilder.Services.AddRazorPages(); //Register Allbuilt in Razor Pages Services
            //WebApplicationBuilder.Services.AddMvc(); //Register built in ALL(MVC/Razor Page/API) Services

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            //Two Service Help enduser(frontend)
            WebApplicationBuilder.Services.AddEndpointsApiExplorer();
            WebApplicationBuilder.Services.AddSwaggerGen();

            WebApplicationBuilder.Services.AddApplicationServices();//Call method

            #region Allow DI For Memory DB(Redis)
            //Singleton=> work as action is run
            WebApplicationBuilder.Services.AddSingleton<IConnectionMultiplexer>((ServiceProvider) =>
            {
                //To Get Connection string from appsetting
                var configurations = WebApplicationBuilder.Configuration.GetConnectionString("Redis");
                return ConnectionMultiplexer.Connect(configurations);

            });
            #endregion

            #region Allow DI for Store DB context class
            //Allow DI for Store DB context class
            // We need To add refernce  from Reposirtoy layer to API layer
            // to allow it to access StoreDbContext class

            // WebApplicationBuilder.Services.AddDbContext<StoreDbContext>();
            //---------------------------------------------------------------------


            // To Open connection string we need to use another override from  AddDbContext

            //WebApplicationBuilder.Services.AddDbContext<StoreDbContext>(option =>
            //{

            //    option.UseSqlServer("Server=.; Database=Talabat.APIs.Demo.Hagar;Trusted_Connection=True");

            //});
            //---------------------------------------------------------------------

            // msh han5ly connection string static kda fi el code hn7tu gwa AppSettings



            WebApplicationBuilder.Services.AddDbContext<StoreDbContext>(option =>
            {

                option.UseSqlServer(WebApplicationBuilder.Configuration.GetConnectionString("DefaultConnection"));

            });
            #endregion


            #region Allow DI for IBasketRepository
             WebApplicationBuilder.Services.AddScoped<IBasketRepository, BasketRepository>();
            ////Or
            //WebApplicationBuilder.Services.AddScoped(typeof(IBasketRepository), typeof(BasketRepository));
            #endregion

         

            #region Allow DI for AppIdentityDbContext
            WebApplicationBuilder.Services.AddDbContext<AppIdentityDbContext>(options =>
            options.UseSqlServer(WebApplicationBuilder
            .Configuration.GetConnectionString("IdentityConnection"))
            //Add (IdentityConnection) To appsetting 

            );
            #endregion




            #region Allow DI for Identity
            WebApplicationBuilder.Services.AddIdentity<AppUser, IdentityRole>(options =>
            {
                //options.Password.RequireDigit = true;
                //options.Password.RequiredUniqueChars = 2;//Each letter can be repeated twice not more
                //options.Password.RequireNonAlphanumeric = true;
            }).AddEntityFrameworkStores<AppIdentityDbContext>();
            #endregion


            #region Authentication
            //WebApplicationBuilder.Services.AddAuthentication(); //Add Default services

            #region Default Schema=Cookie
            //    WebApplicationBuilder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            ////AuthenticationScheme==Bearer Schema
            //.AddJwtBearer(
            ////use this overload to check if token valid or not

            //options =>
            //{
            //    options.TokenValidationParameters = new TokenValidationParameters()
            //    {
            //        //The Recived token must have this things
            //        ValidateIssuer = true,
            //        ValidIssuer = WebApplicationBuilder.Configuration["JWT:ValidIssuer"],
            //        ValidateAudience = true,
            //        ValidAudience = WebApplicationBuilder.Configuration["JWT:ValidAudience"],
            //        ValidateLifetime = true,
            //        ValidateIssuerSigningKey = true,
            //        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(WebApplicationBuilder.Configuration["JWT:Key"]))


            //    };
            //}
            //); 
            #endregion
            //(Schema Parameter)Default Schema => Cookie , but we need to use JWT Schema=Bearer
            //To use This Schema we need to install Package 


            WebApplicationBuilder.Services.AddAuthentication(options =>

            {
                //To change Default schema
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme= JwtBearerDefaults.AuthenticationScheme;

               
            })
       //AuthenticationScheme==Bearer Schema
       .AddJwtBearer(
       //use this overload to check if token valid or not

       options =>
       {
           options.TokenValidationParameters = new TokenValidationParameters()
           {
               //The Recived token must have this things
               ValidateIssuer = true,
               ValidIssuer = WebApplicationBuilder.Configuration["JWT:ValidIssuer"],
               ValidateAudience = true,
               ValidAudience = WebApplicationBuilder.Configuration["JWT:ValidAudience"],
               ValidateLifetime = true,
               ValidateIssuerSigningKey = true,
               IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(WebApplicationBuilder.Configuration["JWT:Key"]))


           };
       }
       );
            #endregion

            #region Allow DI for Token Service
            WebApplicationBuilder.Services.AddScoped<ITokenService, TokenService>();
            #endregion
            #endregion

            var app = WebApplicationBuilder.Build();


            #region allow CLR to Create object from StroeDbContext

            #region Without Logger
            ////Elly e7na hn3mlu da hwa elly clr by3mlu behind the scene lma inject object in constructr
            ////-----
            ////container contains all serices thet work with Scoe DI
            ////unmanaged resource so we need to close connections use=>(using)
            //using var scope =app.Services.CreateScope();
            //var services =scope.ServiceProvider;
            ////-----
            ////Ask CLR to create object from StoreDbContext Explicilty (3shan na 3mlt kol 7aga bnfsy)
            //// lw fi object already mn El StoreDbContext haist5dm the old one
            //var _context = services.GetRequiredService<StoreDbContext>();
            ////To handle any Exceptions
            //try
            //{

            //    _context.Database.MigrateAsync();//Update Database
            //}catch (Exception ex)
            //{
            //    Console.WriteLine(ex.Message);
            //} 
            #endregion

            #region using Logger

            //Elly e7na hn3mlu da hwa elly clr by3mlu behind the scene lma inject object in constructr
            //-----
            //container contains all serices thet work with Scoe DI
            //unmanaged resource so we need to close connections use=>(using)
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            //-----
            //Ask CLR to create object from StoreDbContext Explicilty (3shan na 3mlt kol 7aga bnfsy)
            // lw fi object already mn El StoreDbContext haist5dm the old one
            var _context = services.GetRequiredService<StoreDbContext>();

            //logger 
            var _loggerFactory = services.GetRequiredService<ILoggerFactory>();


            //Identity
            var _IdentityDbContext=services.GetRequiredService<AppIdentityDbContext>();


        
       //Remeber To Allow DI  for identity services

           
            //To handle any Exceptions
            try
            {

               await _context.Database.MigrateAsync();//Update Database
                //Data Seeding
              await  StoreDbContextSeed.SeedAsync(_context);

                await _IdentityDbContext.Database.MigrateAsync();
                var _UserManager = services.GetRequiredService<UserManager<AppUser>>();
                await AppIdentityDbContextSeed.SeedUsersAsyn(_UserManager);
            }
            catch (Exception ex)
            {
               var logger= _loggerFactory.CreateLogger<Program>();
                logger.LogError("an error has being occured during apply the migrarion ");
              //  Console.WriteLine(ex.Message);
            }
            #endregion
            #endregion


            #region Configure middklwares
            app.UseMiddleware<ExceptionMiddleware>(); //Allow Customized Middleware class

            //MiddleWares
            app.UseStaticFiles();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseStatusCodePagesWithReExecute("/errors/{0}");//{0} refers to first parameter will sent after error
            app.UseHttpsRedirection();


            app.UseAuthentication();
            app.UseAuthorization();
           


            app.UseStaticFiles();
            app.MapControllers();//Routing Middle ware=> Default route etc
                                 // hena el route bta3 el app by controller

            #endregion

            app.Run();
        }
    }
}
