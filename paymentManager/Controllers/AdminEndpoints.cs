using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using paymentManager.Models; // Ensure this is present to reference UserProfileDto
using paymentManager.Services;

namespace paymentManager.Controllers
{
    public class AdminUserCreateModel
    {
        public string Email { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string MobileNo { get; set; } = null!;
        public string Role { get; set; } = null!; // Admin specifies the role
    }

    public class AdminUserUpdateModel
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string MobileNo { get; set; } = null!;
        public string Role { get; set; } = null!; // Admin can update the role
    }

    // REMOVED: UserProfileDto definition is now in userAuth/Models/UserProfileDto.cs
    // public class UserProfileDto { ... }

    public static class AdminEndpoints
    {
        public static IEndpointRouteBuilder MapAdminEndpoints(this IEndpointRouteBuilder app)
        {
            var adminGroup = app.MapGroup("/api/admin")
                                .RequireAuthorization(policy => policy.RequireRole("full-admin")); // Protect all admin endpoints

            adminGroup.MapPost("/users", CreateUserByAdmin);
            adminGroup.MapPut("/users/{userId}", UpdateUserByAdmin);
            adminGroup.MapDelete("/users/{userId}", DeleteUserByAdmin);
            adminGroup.MapGet("/users", GetAllUsers);
            adminGroup.MapGet("/users/{userId}", GetUserById);

            return app;
        }

        // Admin creates a new user and sends a set-password link
        private static async Task<IResult> CreateUserByAdmin(
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager,
            [FromBody] AdminUserCreateModel model,
            IPasswordResetTokenService tokenService,
            IEmailService emailService,
            HttpContext httpContext)
        {
            // 1. Check if user already exists
            var existingUser = await userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                return Results.Conflict(new { message = "User with this email already exists." });
            }

            // 2. Create user without password
            var user = new AppUser
            {
                UserName = model.Email,
                Email = model.Email,
                firstName = model.FirstName,
                lastName = model.LastName,
                MobileNo = model.MobileNo,
                EmailConfirmed = true // Assume confirmed since admin is creating
            };

            var result = await userManager.CreateAsync(user);
            if (!result.Succeeded)
            {
                return Results.BadRequest(result.Errors);
            }

            // 3. Assign role using Identity's RoleManager
            if (!await roleManager.RoleExistsAsync(model.Role))
            {
                await roleManager.CreateAsync(new IdentityRole(model.Role));
            }
            var roleResult = await userManager.AddToRoleAsync(user, model.Role);
            if (!roleResult.Succeeded)
            {
                await userManager.DeleteAsync(user);
                return Results.BadRequest(roleResult.Errors);
            }

            // 4. Generate one-time token
            var token = await tokenService.GenerateOneTimeToken(user.Id);
            if (string.IsNullOrEmpty(token))
            {
                await userManager.DeleteAsync(user);
                return Results.Problem("Failed to generate password reset token.");
            }

            // 5. Send email with set-password link
            var setPasswordLink = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}/set-password?token={token}";
            await emailService.SendSetPasswordEmail(model.Email, setPasswordLink);
            Console.WriteLine($"DEBUG: Send set password link to {model.Email}: {setPasswordLink}");

            return Results.Ok(new { message = "User created and set-password link sent.", setPasswordLink });
        }

        // Admin updates user details and role
        private static async Task<IResult> UpdateUserByAdmin(
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager,
            string userId,
            [FromBody] AdminUserUpdateModel model)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Results.NotFound(new { message = "User not found." });
            }

            user.firstName = model.FirstName;
            user.lastName = model.LastName;
            user.MobileNo = model.MobileNo;

            var updateResult = await userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                return Results.BadRequest(updateResult.Errors);
            }

            // Update role using Identity's RoleManager
            var currentRoles = await userManager.GetRolesAsync(user);
            if (!currentRoles.Contains(model.Role))
            {
                var removeResult = await userManager.RemoveFromRolesAsync(user, currentRoles);
                if (!removeResult.Succeeded) return Results.BadRequest(removeResult.Errors);

                if (!await roleManager.RoleExistsAsync(model.Role))
                {
                    await roleManager.CreateAsync(new IdentityRole(model.Role));
                }
                var addResult = await userManager.AddToRoleAsync(user, model.Role);
                if (!addResult.Succeeded) return Results.BadRequest(addResult.Errors);
            }

            return Results.Ok(new { message = "User updated successfully." });
        }

        // Admin deletes a user
        private static async Task<IResult> DeleteUserByAdmin(
            UserManager<AppUser> userManager,
            string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Results.NotFound(new { message = "User not found." });
            }

            var result = await userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                return Results.BadRequest(result.Errors);
            }

            return Results.Ok(new { message = "User deleted successfully." });
        }

        // Admin views all users, returning PascalCase properties for Angular
        private static async Task<IResult> GetAllUsers(UserManager<AppUser> userManager)
        {
            var users = await userManager.Users.ToListAsync();
            var userProfiles = new List<UserProfileDto>();

            foreach (var user in users)
            {
                var roles = await userManager.GetRolesAsync(user);
                userProfiles.Add(new UserProfileDto
                {
                    Id = user.Id,
                    Email = user.Email!,
                    FirstName = user.firstName!,
                    LastName = user.lastName!,
                    MobileNo = user.MobileNo!,
                    Role = roles.FirstOrDefault() ?? "public-user"
                });
            }
            return Results.Ok(userProfiles);
        }

        // Admin views a single user profile, returning PascalCase properties for Angular
        private static async Task<IResult> GetUserById(UserManager<AppUser> userManager, string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Results.NotFound(new { message = "User not found." });
            }

            var roles = await userManager.GetRolesAsync(user);
            var userProfile = new UserProfileDto
            {
                Id = user.Id,
                Email = user.Email!,
                FirstName = user.firstName!,
                LastName = user.lastName!,
                MobileNo = user.MobileNo!,
                Role = roles.FirstOrDefault() ?? "public-user"
            };
            return Results.Ok(userProfile);
        }
    }
}
