
using LoanManagmentWbeApi.Models;
using LoanManagmentWbeApi.Repositories;
using LoanManagmentWbeApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using LoanManagmentWbeApi.Services;
using System.Text.Json.Serialization;

namespace LoanManagmentWbeApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //Json format 
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.PropertyNamingPolicy = null;
                    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                    options.JsonSerializerOptions.WriteIndented = true; //Readabiltiy
                });


            //CORS Policy
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAllOrigin", builder =>
                {
                    builder.WithOrigins("http://localhost:4200")
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials();
                });
            });
            // Add services to the container.

            // 1- Connection String as Middleware
            builder.Services.AddDbContext<LoanManagementDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("WebAPIDBConnection")));

            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<ILoanRepository, LoanRepository>();
            builder.Services.AddScoped<IVerificationRepository, VerificationRepository>();
            builder.Services.AddScoped<IHelpRepository, HelpRepository>();
            builder.Services.AddScoped<IFeedbackRepository, FeedbackRepository>();

            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<ILoanService, LoanService>();
            builder.Services.AddScoped<IVerificationService, VerificationService>();
            builder.Services.AddScoped<IHelpService, HelpService>();
            builder.Services.AddScoped<IFeedbackService, FeedbackService>();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();


            //Register a JWT authentication schema
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(opt =>
                {
                    opt.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                    {
                        ValidateIssuer = true, //Ensures the token was issued by a trusted server
                        ValidateLifetime = true, //Ensures the token is not expired
                        ValidateAudience = true, //Ensures the token is intended for your application
                        ValidateIssuerSigningKey = true, //Ensures the token is sigend with a valid

                        ValidIssuer = builder.Configuration["Jwt:Issuer"], //Ensures the token was iisued by a trusted server
                        ValidAudience = builder.Configuration["Jwt:Issuer"],

                        //Uses a secret key(from appsettings.json) to validate token signature
                        IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
                    };
                });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            //Enable CORS
            app.UseCors("AllowAllOrigin");

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
