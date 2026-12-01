using XYZEvents.API.Middleware;
using XYZEvents.Core.Interfaces.Services;
using XYZEvents.Core.Interfaces.Services.XYZEvents.Infrastructure.Services;
using XYZEvents.Core.Repositories;
using XYZEvents.Core.Repositories;
using XYZEvents.Infrastructure.Data;
using XYZEvents.Infrastructure.Helpers;
using XYZEvents.Infrastructure.Repositories;
using XYZEvents.Infrastructure.Options;
using XYZEvents.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// =====================
// Repositories
// =====================
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IEventRepository, EventRepository>();
builder.Services.AddScoped<IRegistrationRepository, RegistrationRepository>();
builder.Services.AddScoped<ITicketRepository, TicketRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

// =====================
// Services
// =====================
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IRegistrationService, RegistrationService>();
builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IEventSummaryService, EventSummaryService>();

builder.Services.Configure<AiOptions>(builder.Configuration.GetSection(AiOptions.SectionName));
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient();

// =====================
// Helpers
// =====================
builder.Services.AddSingleton<JwtTokenGenerator>();

// =====================
// AutoMapper
// =====================
builder.Services.AddAutoMapper(typeof(XYZEvents.Core.Mappings.UserProfile).Assembly);

// =====================
// DbContext
// =====================
builder.Services.AddDbContext<EventHubDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// =====================
// Authentication — JWT
// =====================
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
    };
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async context =>
        {
            var principal = context.Principal;
            var idValue = principal?.FindFirst("id")?.Value;
            var role = principal?.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            var sessionHash = principal?.FindFirst("session_hash")?.Value;
            if (!int.TryParse(idValue, out var userId)
                || string.IsNullOrEmpty(role)
                || string.IsNullOrEmpty(sessionHash))
            {
                context.Fail("The access token is missing required session claims.");
                return;
            }

            var users = context.HttpContext.RequestServices.GetRequiredService<IUserRepository>();
            var user = await users.GetByIdAsync(userId);
            if (user == null
                || user.Role != role
                || string.IsNullOrEmpty(user.RefreshToken)
                || !string.Equals(
                    sessionHash,
                    JwtTokenGenerator.GetSessionHash(user.RefreshToken),
                    StringComparison.Ordinal))
            {
                context.Fail("The access token has been invalidated.");
            }
        }
    };
});

builder.Services.AddAuthorization();

// =====================
// CORS
// =====================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularClient", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// =====================
// Localization
// =====================
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[] { "en", "ar" };
    options.SetDefaultCulture("en")
           .AddSupportedCultures(supportedCultures)
           .AddSupportedUICultures(supportedCultures)
           .RequestCultureProviders.Insert(0, new QueryStringRequestCultureProvider());
});

// =====================
// Swagger
// =====================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "XYZEvents.API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Enter JWT token like: Bearer {token}",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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

builder.Services.AddControllers();

// =====================
var app = builder.Build();
// =====================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseCors("AllowAngularClient");
app.UseRequestLocalization();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();