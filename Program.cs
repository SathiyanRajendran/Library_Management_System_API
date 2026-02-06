
using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using AutoMapper;
using FluentValidation;
using Library_Management_System.DataContext;
using Library_Management_System.DTOs.Auth;
using Library_Management_System.DTOs.Book;
using Library_Management_System.Middlewares;
using Library_Management_System.Repositories.Implementations;
using Library_Management_System.Repositories.Interfaces;
using Library_Management_System.Services.Implementations;
using Library_Management_System.Services.Interfaces;
using Library_Management_System.Swagger;
using Library_Management_System.UOW.Implementations;
using Library_Management_System.UOW.Interaces;
using Library_Management_System.Validators.Auth;
using Library_Management_System.Validators.Book;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;




namespace Library_Management_System
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);
            Console.WriteLine($"Environment: {builder.Environment.EnvironmentName}");

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        //  builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                // Define JWT Bearer scheme
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter JWT token as: Bearer {your token}"
                });

                // GLOBAL APPLICATION
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });
            builder.Services.ConfigureOptions<ConfigureSwaggerOptions>();


            builder.Services.AddDbContext<LibraryDbContext>(options =>
                options.UseSqlServer(
                builder.Configuration.GetConnectionString("DefaultConnection")
                ));
            builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IBookService, BookService>();
            builder.Services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
            })
            .AddMvc()
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });
            builder.Services.AddScoped<IValidator<BookCreateDto>, BookCreateDtoValidator>();
            builder.Services.AddScoped<ITokenService, TokenService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IValidator<LoginRequestDto>, LoginRequestDtoValidator>();
            builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
                        ValidAudience = builder.Configuration["JwtSettings:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:Key"])
                        ),
                        RoleClaimType = ClaimTypes.Role,
                        NameClaimType = ClaimTypes.Name
                    };
                });

            //Policy-Based Authorization
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("CanManageBooks", policy =>
                    policy.RequireClaim("permission", "Book.Manage"));
            });
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("CanReadBooks", policy =>
                {
                    policy.RequireRole("Admin");
                    policy.RequireClaim("permission", "Book.Read");
                });
            });
            //InMemory Caching
            builder.Services.AddMemoryCache();
            //builder.Services.AddResponseCaching();

            //Output Cache
            builder.Services.AddOutputCache();

            //Redis Cache
            builder.Services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = "localhost:6379";
                options.InstanceName = "LibraryApp:";
            });

            //RateLimiting
            builder.Services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                // Policy: Strict (Login API)
                options.AddFixedWindowLimiter("login", limiterOptions =>
                {
                    limiterOptions.PermitLimit = 5;
                    limiterOptions.Window = TimeSpan.FromMinutes(1);
                    limiterOptions.QueueLimit = 0;
                });

                // Policy: Books Read
                options.AddSlidingWindowLimiter("books-read", limiterOptions =>
                {
                    limiterOptions.PermitLimit = 10;
                    limiterOptions.Window = TimeSpan.FromMinutes(1);
                    limiterOptions.SegmentsPerWindow = 4;
                    limiterOptions.QueueLimit = 0;
                });

                //For throttling
                options.AddConcurrencyLimiter("throttle", limiterOptions =>
                {
                    limiterOptions.PermitLimit = 5;   // only 5 concurrent requests
                    limiterOptions.QueueLimit = 10;   // others wait
                    limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                });
            });




            var app = builder.Build();
            app.UseMiddleware<GlobalLoggingMiddleware>();


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    var provider = app.Services
                        .GetRequiredService<IApiVersionDescriptionProvider>();

                    foreach (var description in provider.ApiVersionDescriptions)
                    {
                        options.SwaggerEndpoint(
                            $"/swagger/{description.GroupName}/swagger.json",
                            description.GroupName.ToUpperInvariant());
                    }
                });
            }
           
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            // Rate limiting AFTER auth so we can limit per user
            app.UseRateLimiter();

            //OutputCache MUST be here
            app.UseOutputCache();

            //Exception middleware AFTER OutputCache
            app.UseMiddleware<GlobalExceptionMiddleware>();

            //app.UseResponseCaching();
          

            app.MapControllers();

            app.Run();
        }
    }
}
