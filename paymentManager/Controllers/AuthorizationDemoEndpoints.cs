using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using paymentManager.Models;

namespace paymentManager.Controllers
{
    public static class AuthorizationDemoEndpoints
    {
        public static IEndpointRouteBuilder MapAuthorizationDemoEndpoints(this IEndpointRouteBuilder app)
        {
            // Transport and Logistics pages - accessible by 'transport-administrator' and 'full-admin'
            app.MapGet("/transport-dashboard", TransportDashboard).RequireAuthorization(policy => policy.RequireRole("transport-administrator", "full-admin"));
            app.MapGet("/logistics-report", LogisticsReport).RequireAuthorization(policy => policy.RequireRole("transport-administrator", "full-admin"));

            // Green Leaf pages - accessible by 'floor-manager' and 'full-admin'
            app.MapGet("/green-leaf-entry", GreenLeafEntry).RequireAuthorization(policy => policy.RequireRole("floor-manager", "full-admin"));
            app.MapGet("/tea-quality-check", TeaQualityCheck).RequireAuthorization(policy => policy.RequireRole("floor-manager", "full-admin"));

            // Full Admin only pages
            app.MapGet("/admin-settings", AdminSettings).RequireAuthorization(policy => policy.RequireRole("full-admin"));
            app.MapGet("/user-management", UserManagement).RequireAuthorization(policy => policy.RequireRole("full-admin"));

            // General authenticated access (e.g., for dashboard)
            app.MapGet("/general-dashboard", GeneralDashboard).RequireAuthorization();

            return app;
        }

        // Example endpoints for Transport and Logistics
        private static IResult TransportDashboard() { return Results.Ok("Welcome to Transport Dashboard!"); }
        private static IResult LogisticsReport() { return Results.Ok("Logistics Report Data."); }

        // Example endpoints for Green Leaf
        private static IResult GreenLeafEntry() { return Results.Ok("Green Leaf Entry Form."); }
        private static IResult TeaQualityCheck() { return Results.Ok("Tea Quality Check Details."); }

        // Example endpoints for Full Admin
        private static IResult AdminSettings() { return Results.Ok("Admin Settings Page."); }
        private static IResult UserManagement() { return Results.Ok("User Management Interface."); }

        // Example for general authenticated users
        private static IResult GeneralDashboard() { return Results.Ok("Welcome to the General Dashboard!"); }
    }
}
