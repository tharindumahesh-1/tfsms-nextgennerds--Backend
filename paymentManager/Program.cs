//// Program.cs (or Startup.cs in older .NET Core versions)
//// This file configures your .NET application's services and request pipeline.

//using Microsoft.AspNetCore.Builder;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Microsoft.OpenApi.Models;
//using paymentManager.Data; // Make sure this namespace matches your project structure
//using paymentManager.Services; // This is crucial for GreenLeafDataService and IncentiveDataService
//using System;
//using System.Text.Json.Serialization;
//using Microsoft.Extensions.Logging; // Added for logging

//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//builder.Services.AddControllers()
//    .AddJsonOptions(options =>
//    {
//        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
//        options.JsonSerializerOptions.PropertyNamingPolicy = null;
//        options.JsonSerializerOptions.WriteIndented = true;
//    });

//// 1. Configure your database context
//var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//  options.UseSqlServer(connectionString, sqlOptions => sqlOptions.EnableRetryOnFailure(
//            maxRetryCount: 5,
//            maxRetryDelay: TimeSpan.FromSeconds(30),
//            errorNumbersToAdd: null)));

//// 2. Register your GreenLeafDataService for dependency injection
////builder.Services.AddScoped<GreenLeafDataService>();

////// Register the new service
////builder.Services.AddScoped<IncentiveDataService>();

//// Register additional services (from previous context)
//builder.Services.AddScoped<ISupplierService, SupplierService>();
//builder.Services.AddScoped<GreenLeafService>(); // Assuming this is a different GreenLeafService than GreenLeafDataService
//builder.Services.AddScoped<IPaymentService, PaymentService>();
//builder.Services.AddScoped<IAdvanceService, AdvanceService>();
//builder.Services.AddScoped<IDebtService, DebtService>();
//builder.Services.AddScoped<IIncentiveService, IncentiveService>();
//builder.Services.AddScoped<IDenaturedTeaService, DenaturedTeaService>();
//builder.Services.AddScoped<ITeaReturnService, TeaReturnService>();
//builder.Services.AddScoped<IInvoiceService, InvoiceService>();

//// Add logging
//builder.Logging.ClearProviders();
//builder.Logging.AddConsole();
//builder.Logging.AddDebug();

//// Add CORS policy to allow your Angular app to connect
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowAngularApp",
//        policy =>
//        {
//            policy.AllowAnyOrigin() // More permissive for development
//                  .AllowAnyMethod()
//                  .AllowAnyHeader();
//        });
//});

//// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen(c =>
//{
//    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Tea Payment API", Version = "v1" });
//});

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseDeveloperExceptionPage();
//    app.UseSwagger();
//    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Tea Payment API v1"));
//}

//app.UseHttpsRedirection(); // Keep this if you want to enforce HTTPS

//// Use CORS before routing
//app.UseCors("AllowAngularApp");

//app.UseAuthorization();

//app.MapControllers();

//// Apply migrations automatically in development
//if (app.Environment.IsDevelopment())
//{
//    using (var scope = app.Services.CreateScope())
//    {
//        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
//        dbContext.Database.Migrate();
//    }
//}

//app.Run();

using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using paymentManager.Data;
using paymentManager.Services;
using paymentManager.Models; // Ensure this is present for your models
using System;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// Configure your database context
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
  options.UseSqlServer(connectionString));

// Register your services for dependency injection
//builder.Services.AddScoped<GreenLeafDataService>();
//builder.Services.AddScoped<IncentiveDataService>();

// Register additional services (from previous context)
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<GreenLeafService>(); // Assuming this is a different GreenLeafService if it exists
builder.Services.AddScoped<IPaymentService, PaymentService>();
//builder.Services.AddScoped<IAdvanceService, AdvanceService>();
//builder.Services.AddScoped<IDebtService, DebtService>();
builder.Services.AddScoped<IIncentiveService, IncentiveService>();
builder.Services.AddScoped<IDenaturedTeaService, DenaturedTeaService>();
builder.Services.AddScoped<ITeaReturnService, TeaReturnService>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
// Register the new SupplierTotalPaymentRecordService
builder.Services.AddScoped<ISupplierTotalPaymentRecordService, SupplierTotalPaymentRecordService>();

// Add logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Configure CORS policy to allow your Angular app to connect
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy =>
        {
            policy.AllowAnyOrigin() // More permissive for development
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Tea Payment API", Version = "v1" });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Tea Payment API v1"));
}

app.UseHttpsRedirection(); // Keep this if you want to enforce HTTPS

// Use CORS before routing
app.UseCors("AllowAngularApp");

app.UseAuthorization();

app.MapControllers();

// Apply migrations automatically in development
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        dbContext.Database.Migrate();
    }
}

app.Run();
