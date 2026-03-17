using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RestorantApi.Data;
using RestorantApi.Modules;
using RestorantApi.Profiles;
using RestorantApi.Repositories;
using RestorantApi.Services;
using RestorantApi.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// DATABASE (EF Core)
// ==========================================
builder.Services.AddDbContext<RestorantDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// ==========================================
// AUTOMAPPER
// ==========================================
builder.Services.AddAutoMapper(
    typeof(MenuProfile),
    typeof(ProductProfile)
);

//==========================================
//AUTHORE 
//===========================================
builder.Services.AddScoped<IAuthService, AuthService>();

// ==========================================
// REPOSITORIES
// ==========================================

builder.Services.AddScoped<IRepository<Menu>, EFRepository<Menu>>();
builder.Services.AddScoped<IRepository<Product>, EFRepository<Product>>();
builder.Services.AddScoped<IRepository<User>, EFRepository<User>>();

// ==========================================
// SERVICES
// ==========================================

builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<JwtService>();

// ==========================================
// JWT AUTHENTICATION
// ==========================================
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,

            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidAudience = builder.Configuration["JwtSettings:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    builder.Configuration["JwtSettings:Key"]!
                )
            )
        };
    });

// ==========================================
// CORS (Angular üçün)
// ==========================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});

// ==========================================
// CONTROLLERS
// ==========================================
builder.Services.AddControllers();

// ==========================================
// SWAGGER + JWT SUPPORT
// ==========================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Restorant API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Bearer {token}"
    });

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

var app = builder.Build();

// ==========================================
// MIDDLEWARE PIPELINE
// ==========================================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseCors("AllowAngularApp");
app.UseRouting();
app.UseHttpsRedirection();

app.UseAuthentication();   // ƏVVƏL
app.UseAuthorization();    // SONRA

app.MapControllers();

app.Run();






