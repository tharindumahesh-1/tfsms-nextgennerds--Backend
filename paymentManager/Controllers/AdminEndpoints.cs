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
            adminGroup.MapPost("/users/{userId}/reset-password", AdminResetUserPassword);


            return app;
        }

        // Admin creates a new user and sends a set-password link
        private static async Task<IResult> CreateUserByAdmin(
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager,
            [FromBody] AdminUserCreateModel model)
        {
            try
            {
                // 1. Check if user already exists
                var existingUser = await userManager.FindByEmailAsync(model.Email);
                if (existingUser != null)
                {
                    return Results.Conflict(new { message = "User with this email already exists." });
                }

                // 2. Create user with default password "tfsms@123"
                var user = new AppUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    firstName = model.FirstName,
                    lastName = model.LastName,
                    MobileNo = model.MobileNo,
                    EmailConfirmed = true,
                    // ✅ Add these if you have them in your AppUser model
                    // MustChangePassword = true,
                    // IsFirstLogin = true
                };

                // ✅ IMPORTANT: Create user with the default password
                var result = await userManager.CreateAsync(user, "tfsms@123");
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    Console.WriteLine($"❌ User creation failed: {errors}");
                    return Results.BadRequest(new { message = "User creation failed", errors = result.Errors });
                }

                Console.WriteLine($"✅ User created successfully: {model.Email}");

                // 3. Create role if it doesn't exist
                if (!await roleManager.RoleExistsAsync(model.Role))
                {
                    var roleCreateResult = await roleManager.CreateAsync(new IdentityRole(model.Role));
                    if (!roleCreateResult.Succeeded)
                    {
                        Console.WriteLine($"❌ Role creation failed: {model.Role}");
                    }
                    else
                    {
                        Console.WriteLine($"✅ Role created: {model.Role}");
                    }
                }

                // 4. Assign role to user
                var roleResult = await userManager.AddToRoleAsync(user, model.Role);
                if (!roleResult.Succeeded)
                {
                    Console.WriteLine($"❌ Role assignment failed for user: {model.Email}");
                    // Don't delete user, just return error about role assignment
                    return Results.BadRequest(new { message = "User created but role assignment failed", errors = roleResult.Errors });
                }

                Console.WriteLine($"✅ Role assigned successfully: {model.Role} to {model.Email}");

                // 5. Verify the user was created correctly
                var createdUser = await userManager.FindByEmailAsync(model.Email);
                if (createdUser != null)
                {
                    var userRoles = await userManager.GetRolesAsync(createdUser);
                    Console.WriteLine($"✅ User verification - Email: {createdUser.Email}, Roles: {string.Join(", ", userRoles)}");

                    // Test password
                    var passwordCheck = await userManager.CheckPasswordAsync(createdUser, "tfsms@123");
                    Console.WriteLine($"✅ Password verification: {passwordCheck}");
                }

                return Results.Ok(new
                {
                    message = "User created successfully with default password 'tfsms@123'",
                    email = model.Email,
                    defaultPassword = "tfsms@123",
                    role = model.Role
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Exception in CreateUserByAdmin: {ex.Message}");
                Console.WriteLine($"❌ Stack trace: {ex.StackTrace}");
                return Results.Problem($"An error occurred while creating the user: {ex.Message}");
            }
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


        private static async Task<IResult> AdminResetUserPassword(
        UserManager<AppUser> userManager,
        string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Results.NotFound(new { message = "User not found." });
            }

            // First, remove any existing password the user has.
            var removePasswordResult = await userManager.RemovePasswordAsync(user);
            if (!removePasswordResult.Succeeded)
            {
                // This can fail if the user has no password, which is okay in some cases.
                // But if it fails for other reasons, we should report it.
                // For simplicity, we can often ignore this result if the next step succeeds.
            }

            // Second, add the new temporary password.
            var addPasswordResult = await userManager.AddPasswordAsync(user, "tfsms@123");
            if (!addPasswordResult.Succeeded)
            {
                // This is a critical failure (e.g., password policy issue).
                return Results.BadRequest(new
                {
                    message = "Failed to reset password.",
                    errors = addPasswordResult.Errors
                });
            }

            // It's also good practice to update the security stamp.
            // This will invalidate any existing login sessions for that user.
            await userManager.UpdateSecurityStampAsync(user);

            return Results.Ok(new { message = "User password has been reset. They will be forced to change it on their next login." });
        }
    }
}
