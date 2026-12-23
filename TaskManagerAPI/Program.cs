using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;
using TaskManagerAPI.Data;
using TaskManagerAPI.MiddleWare;
using TaskManagerAPI.Models;
using TaskManagerAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext());

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//DB Connection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()));

// ----- Authentication services -----

// The service that registers users and issues tokens
builder.Services.AddScoped<IAuthService, AuthService>();

// The built-in hasher that turns passwords into salted hashes
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// Tell ASP.NET Core to use JWT bearer tokens to identify users
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // These rules decide whether an incoming token is accepted.
        // They must match the values used when the token was created
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,             // Token must come from our API
            ValidateAudience = true,           // Token must be meant for our API
            ValidateLifetime = true,           // Expired tokens are rejected
            ValidateIssuerSigningKey = true,   // Signature must match our secret key
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<ICategoryService, CategoryService>();

builder.Services.AddScoped<ITaskService, TaskService>();

var app = builder.Build();

app.UseExceptionHandler();      // catches errors from everything below it
app.UseSerilogRequestLogging(); // one summary log line per request

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// ----- Middleware pipeline (after builder.Build()) -----

app.UseHttpsRedirection();

app.UseAuthentication();   // Step 1: read the token and work out WHO is calling
app.UseAuthorization();    // Step 2: check whether that user is ALLOWED to call this endpoint
                           // The order matters: authorization needs authentication to run first

app.MapControllers();

app.Run();