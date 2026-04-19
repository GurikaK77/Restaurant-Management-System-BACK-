using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Restaurant_Reservation_System.Dal.Repositories;
using Restaurant_Reservation_System.Data;
using Restaurant_Reservation_System.Service;
using Restaurant_Reservation_System.Service.Interfaces;
using Restaurant_Reservation_System.Service.Mapping;
using Restaurant_Reservation_System.Service.Services;
using RestaurantProject.DAL.Repositories;
using System.Security.Claims;
using System.Text;

namespace Restaurant_Reservation_System.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngular", policy =>
                policy.WithOrigins("http://localhost:4200")
                      .AllowAnyHeader()
                      .AllowAnyMethod());
               // options.AddPolicy("AllowAngular", policy =>
               //policy.WithOrigins("http://localhost:60499")
               //      .AllowAnyHeader()
               //      .AllowAnyMethod());
            });

            // DB connection
            builder.Services.AddDbContext<RestaurantContext>(options => {
                options.UseSqlServer(builder.Configuration.GetConnectionString("RestaurantDBConnection"));
            });

            builder.Services.AddScoped<DbContext, RestaurantContext>();

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JWTConfig:Key"])),

            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,

            // 🔥 Tell ASP.NET which claim to use for roles
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.NameIdentifier
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                // If token is in cookies (optional)
                if (context.Request.Cookies.ContainsKey("Token"))
                {
                    context.Token = context.Request.Cookies["Token"];
                }

                // Or fallback: read from Authorization header
                if (string.IsNullOrEmpty(context.Token) &&
                    context.Request.Headers.ContainsKey("Authorization"))
                {
                    var authHeader = context.Request.Headers["Authorization"].ToString();
                    if (authHeader.StartsWith("Bearer "))
                    {
                        context.Token = authHeader.Substring("Bearer ".Length).Trim();
                    }
                }

                return Task.CompletedTask;
            }
        };
    });

            // ეს კოდი არის პროგრამის კონფიგურაციის ნაწილი (Program.cs), სადაც ხდება აპლიკაციის ძირითადი სეტაპი.

            // AddCors ნაწილი აძლევს უფლებას Angular აპლიკაციას (localhost:4200) დაუკავშირდეს API-ს.

            // AddDbContext აკონფიგურირებს მონაცემთა ბაზასთან (SQL Server) კავშირს ConnectionString-ის გამოყენებით.

            // AddAuthentication და AddJwtBearer აყენებს JWT ავტენტიფიკაციას.
            // აქ მოწმდება ტოკენის სისწორე (key, ვადა და ა.შ).

            // TokenValidationParameters განსაზღვრავს როგორ მოხდეს ტოკენის ვალიდაცია 
            // (მაგ: role claim, user id claim).

            // OnMessageReceived იძენს ტოკენს request-იდან:
            // ჯერ ამოწმებს cookies-ში ("Token"), 
            // თუ არ არის — იღებს Authorization header-იდან (Bearer token).

            // გამოიყენება API-ს დაცულ endpoints-ზე ავტორიზაციისთვის.



            builder.Services.AddControllers();
            builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);

            // Add repositories to the container
            builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
            builder.Services.AddScoped<IPersonRepository, PersonRepository>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IRoleUserRepository, RoleUserRepository>();
            builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
            builder.Services.AddScoped<IRestaurantRepository, RestaurantRepository>();
            builder.Services.AddScoped<IMenuRepository, MenuRepository>();
            builder.Services.AddScoped<IMenuItemRepository, MenuItemRepository>();
            builder.Services.AddScoped<IRoleRepository, RoleRepository>();  
            builder.Services.AddScoped<ITableRepository, TableRepository>();




            // Add services to the container
            builder.Services.AddScoped<IPersonService, PersonService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IRoleUserService, RoleUserService>();
            builder.Services.AddScoped<IReservationService, ReservationService>();
            builder.Services.AddScoped<IRestaurantService, RestaurantService>();
            builder.Services.AddScoped<IMenuService, MenuService>();
            builder.Services.AddScoped<IMenuItemService, MenuItemService>();
            builder.Services.AddScoped<IRoleService, RoleService>();
            builder.Services.AddScoped<ITableService, TableService>();




            builder.Services.AddScoped<IImageService, ImageService>();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            app.UseCors("AllowAngular");

            app.UseHttpsRedirection();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
