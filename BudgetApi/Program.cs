using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;
using Microsoft.EntityFrameworkCore;
using BudgetApi.Data;
using BudgetApi.Entities;
using BudgetApi.Repositories;
using BudgetApi.Services;
using BudgetApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlServerOptionsAction: sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null);
        }));

// Dependency Injection
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<BudgetRepository>();
builder.Services.AddScoped<BudgetService>();
builder.Services.AddScoped<EnvelopeRepository>();
builder.Services.AddScoped<EnvelopeService>();
builder.Services.AddScoped<PlanRepository>();
builder.Services.AddScoped<PlanService>();
builder.Services.AddScoped<TransactionRepository>();
builder.Services.AddScoped<TransactionService>();
builder.Services.AddScoped<AuthorizationService>();


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var azureAdB2C = builder.Configuration.GetSection("AzureAdB2C");
        options.Authority = $"{azureAdB2C["Instance"]}/{azureAdB2C["TenantId"]}/";
        options.Audience = azureAdB2C["Audience"];
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = $"{azureAdB2C["Instance"]}/{azureAdB2C["TenantId"]}/",
            ValidateAudience = true,
            ValidAudience = azureAdB2C["Audience"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AuthZPolicy", policy =>
    {
        policy.RequireClaim("scp", "access_as_user");
    });
});



builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowedOrigins", policy =>
        policy.WithOrigins("http://localhost:3001", "https://budget.runasp.net", "https://localhost:7083")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseCors("AllowedOrigins");

app.UseAuthentication();
// Add UserContext middleware after authentication but before authorization
app.UseUserContext();
app.UseAuthorization();

app.MapControllers();

app.Run();
