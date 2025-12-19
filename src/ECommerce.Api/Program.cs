using System.Text;
using System.Text.Json;
using ECommerce.Api;
using ECommerce.Api.Authorization;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Interfaces.Otp;
using ECommerce.Application.Common.Settings;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;
using ECommerce.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using ECommerce.Api.Middleware;
using ECommerce.Api.Services;
using ECommerce.Application.Common.Mappings;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Auth.Commands.Login;
using ECommerce.Domain.Common;
using ECommerce.Domain.Interfaces;
using ECommerce.Infrastructure.Persistence.Repositories;
using ECommerce.Infrastructure.Services.Otp;
using ECommerce.Infrastructure.Services.Payment;
using ECommerce.Infrastructure.Services.Shipping;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ECommerceConnectionString"),
        sqlOptions => sqlOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)));

builder.Services.AddSingleton<ExceptionHandlerMiddleware>();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
builder.Services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
builder.Services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<AppDbContext>());

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(LoginCommandHandler).Assembly);
    
    // Đọc license key từ config (User Secrets hoặc appsettings)
    var licenseKey = builder.Configuration["MediatR:LicenseKey"];
    if (!string.IsNullOrEmpty(licenseKey))
    {
        cfg.LicenseKey = licenseKey;
    }
});

// Mail Config (used by EmailOtpSender)
builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));

// OTP Services
builder.Services.Configure<OtpSettings>(builder.Configuration.GetSection("OtpSettings"));
builder.Services.AddScoped<IOtpGenerator, NumericOtpGenerator>();
builder.Services.AddScoped<IOtpHasher, HmacSha256OtpHasher>();
builder.Services.AddScoped<IOtpSender, EmailOtpSender>();
builder.Services.AddScoped<IOtpService, OtpService>();

// Redis for OTP Storage (tự động hết hạn với TTL, không cần cleanup)
builder.Services.Configure<RedisSettings>(builder.Configuration.GetSection("RedisSettings"));
var redisConnectionString = builder.Configuration["RedisSettings:ConnectionString"] ?? "localhost:6379";
builder.Services.AddSingleton<StackExchange.Redis.IConnectionMultiplexer>(
    StackExchange.Redis.ConnectionMultiplexer.Connect(redisConnectionString));
builder.Services.AddScoped<IOtpStorage, RedisOtpStorage>();

// Repository Patern and Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IAttributeRepository, AttributeRepository>();
builder.Services.AddScoped<IAttributeValueRepository, AttributeValueRepository>();
builder.Services.AddScoped<ISkuRepository, SkuRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<ICouponRepository, CouponRepository>();
builder.Services.AddScoped<IAddressRepository, AddressRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddAutoMapper(typeof(MappingProfile));

// Memory Cache for GHN location data
builder.Services.AddMemoryCache();

// GHN Location Service
builder.Services.Configure<GhnSettings>(builder.Configuration.GetSection(GhnSettings.SectionName));
builder.Services.AddHttpClient<IGhnLocationService, GhnLocationService>();
builder.Services.AddHttpClient<IGhnShippingService, GhnShippingService>();
builder.Services.AddScoped<ICouponService, CouponService>();
builder.Services.AddScoped<IShippingCalculator, ShippingCalculator>();

// Payment Services
builder.Services.Configure<VnPaySettings>(builder.Configuration.GetSection(VnPaySettings.SectionName));
builder.Services.Configure<MomoSettings>(builder.Configuration.GetSection(MomoSettings.SectionName));

// Register VnPay service
builder.Services.AddKeyedScoped<IPaymentService, VnPayService>("vnpay");

// Register MoMo service with HttpClient
builder.Services.AddHttpClient<MomoService>();
builder.Services.AddKeyedScoped<IPaymentService, MomoService>("momo");

// Register Payment Service Factory
builder.Services.AddScoped<IPaymentServiceFactory, PaymentServiceFactory>();

// Authentication and Author
builder.Services.Configure<JwtTokenSettings>(builder.Configuration.GetSection("JwtTokenSettings"));
builder.Services.AddScoped<SignInManager<AppUser>, SignInManager<AppUser>>();
builder.Services.AddScoped<UserManager<AppUser>, UserManager<AppUser>>();
builder.Services.AddScoped<RoleManager<AppRole>, RoleManager<AppRole>>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

builder.Services.AddHttpContextAccessor(); 
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services
    .AddIdentity<AppUser, AppRole>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.Configure<IdentityOptions>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 8;
    options.Password.RequiredUniqueChars = 1;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = true;
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.CustomOperationIds(apiDesc => apiDesc.TryGetMethodInfo(out var methodInfo) ? methodInfo.Name : null);
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Ecommerce API",
        Version = "v1",
        Description = "Ecommerce API"
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter a valid token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Id = "Bearer",
                    Type = ReferenceType.SecurityScheme
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(cfg =>
{
    cfg.RequireHttpsMetadata = false;
    cfg.SaveToken = true;
    cfg.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = builder.Configuration["JwtTokenSettings:Issuer"],
        ValidAudience = builder.Configuration["JwtTokenSettings:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            builder.Configuration["JwtTokenSettings:Key"] ??
            throw new InvalidOperationException("JWT signing key is not configured.")))
    };
    cfg.Events = new JwtBearerEvents
    {
        OnChallenge = context =>
        {
            context.HandleResponse();
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            var response = ApiResponse.Fail(
                "Bạn cần được xác thực để truy cập tài nguyên này.",
                ErrorCodes.Unauthorized,
                new Dictionary<string, string[]>
                    { { "Error", ["Access Token không được cung cấp hoặc không hợp lệ."] } }
            );
            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        },
        OnForbidden = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json";

            var response = ApiResponse.Fail(
                "Bạn không có quyền truy cập tài nguyên này.",
                ErrorCodes.Forbidden,
                new Dictionary<string, string[]> { { "Error", ["Quyền hạn không đủ."] } }
            );
            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    };
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Ecommerce API v1");
        c.DisplayOperationId();
        c.DisplayRequestDuration();
        c.EnablePersistAuthorization();
    });
}

app.UseMiddleware<ExceptionHandlerMiddleware>();
app.UseHttpsRedirection();
app.MapControllers();
await app.MigrateDatabaseAsync();

app.Run();