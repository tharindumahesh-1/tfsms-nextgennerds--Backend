

// --- MERGED USING STATEMENTS ---
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using paymentManager.Controllers;
using paymentManager.Data;
using paymentManager.Extentions;
using paymentManager.Models;
using paymentManager.Services;
using System.Text.Json.Serialization;
using OfficeOpenXml;
// For IEmailService, etc.

// --- 1. CONFIGURE THE BUILDER ---
var builder = WebApplication.CreateBuilder(args);
ExcelPackage.LicenseContext = LicenseContext.NonCommercial;


// --- Logging Configuration (from file 1) ---
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();



// --- Controller Configuration with JSON Options (from file 1) ---
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Kept for compatibility with your existing payment manager controllers
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// --- COMBINED SERVICE REGISTRATIONS ---

// DbContext, Identity, and Auth Configuration (from file 2, using extension methods)
// These extensions will set up the DbContext, Identity services, and JWT authentication.
builder.Services.InjectDbContext(builder.Configuration)
                .AddAppConfig(builder.Configuration)
                .AddIdentityHandlersAndStores()
                .ConfigureIdentityOptions()
                .AddIdentityAuth(builder.Configuration);


// Payment Manager Services (from file 1)

builder.Services.AddScoped<IPasswordResetTokenService, PasswordResetTokenService>();
builder.Services.AddScoped<IEmailService, ConsoleEmailService>();
builder.Services.AddScoped<RoleManager<IdentityRole>>();
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<GreenLeafService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IIncentiveService, IncentiveService>();
builder.Services.AddScoped<IDenaturedTeaService, DenaturedTeaService>();
builder.Services.AddScoped<ITeaReturnService, TeaReturnService>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<ISupplierTotalPaymentRecordService, SupplierTotalPaymentRecordService>();

builder.Services.AddSwaggerExplorer();
builder.Services.AddEndpointsApiExplorer(); // Still useful for base API exploration

// --- 2. BUILD THE APPLICATION ---
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        // Call your seeder method
        await paymentManager.Data.DbSeeder.SeedRolesAndAdminAsync(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

// --- 3. CONFIGURE THE HTTP REQUEST PIPELINE ---

// Configure Development-specific middleware
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();

    // Use the Swagger configuration from the auth setup (file 2)
    app.ConfigureSwaggerExplorer();

    // Automatically apply migrations on startup (from file 1)
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        try
        {
            dbContext.Database.Migrate();
        }
        catch (Exception ex)
        {
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "An error occurred while migrating the database.");
        }
    }
}

app.ConfigureCORS(builder.Configuration)
   .AddIdentityAuthMiddlewares();

// Standard middleware pipeline
app.UseHttpsRedirection();

// Use the CORS policy defined above

// Add Authentication and Authorization middleware (from file 2's extension)
// This MUST be before MapControllers and other endpoints.

// Map all endpoints
app.MapControllers(); // For your existing payment manager API controllers

// Map Identity and custom minimal API endpoints (from file 2)
app.MapGroup("/api")
   .MapIdentityApi<AppUser>();

app.MapGroup("/api")
   .MapIdentityUserEndpoints();

app.MapAccountEndpoints();

app.MapGroup("/api")
   .MapAuthorizationDemoEndpoints();

app.MapGroup("/api")
   .MapAdminEndpoints();

app.MapGroup("/api")
   .MapPasswordResetEndpoints();

if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        dbContext.Database.Migrate();
    }
}


// --- 4. RUN THE APPLICATION ---
app.Run();
