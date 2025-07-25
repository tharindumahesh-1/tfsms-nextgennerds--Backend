using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using paymentManager.Models;
using Microsoft.AspNetCore.Mvc; // Ensure this is present to reference UserProfileDto

namespace paymentManager.Controllers
{
    /// <summary>
    /// Model for receiving user profile update data.
    /// </summary>
    public class UserProfileUpdateModel
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string MobileNo { get; set; } = null!;
    }

    public class ChangePasswordModel
    {
        public string CurrentPassword { get; set; } = null!;
        public string NewPassword { get; set; } = null!;
    }

    /// <summary>
    /// Defines minimal API endpoints for user account management.
    /// </summary>
    public static class AccountEndpoints
    {
        /// <summary>
        /// Maps the account-related endpoints.
        /// </summary>
        public static IEndpointRouteBuilder MapAccountEndpoints(this IEndpointRouteBuilder app)
        {
            // Maps directly to /api/UserProfile to fix 404
            var accountGroup = app.MapGroup("/api/UserProfile").RequireAuthorization();
            // Authenticated users can view their profile
            accountGroup.MapGet("/", GetUserProfile);
            // Authenticated users can update their profile
            accountGroup.MapPut("/", UpdateUserProfile);
            accountGroup.MapPost("/change-password", ChangeUserPassword);

            return app;
        }

        /// <summary>
        /// Gets the profile information for the currently authenticated user.
        /// </summary>
        private static async Task<IResult> GetUserProfile(
          ClaimsPrincipal user,
          UserManager<AppUser> userManager)
        {
            // Find the user ID from the claims. Ensure you are adding "userID" as a claim during login.
            var userIdClaim = user.Claims.FirstOrDefault(x => x.Type == "userID" || x.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return Results.Unauthorized();
            }

            var userDetails = await userManager.FindByIdAsync(userIdClaim.Value);

            if (userDetails == null)
            {
                return Results.NotFound(new { message = "User profile not found." });
            }

            var roles = await userManager.GetRolesAsync(userDetails); // Get user's roles

            // Return a detailed user profile object
            return Results.Ok(
              new UserProfileDto // Use the shared DTO
              {
                  Id = userDetails.Id,
                  Email = userDetails.Email!,
                  FirstName = userDetails.firstName!,
                  LastName = userDetails.lastName!,
                  MobileNo = userDetails.MobileNo!,
                  Role = roles.FirstOrDefault() ?? "public-user"
              });
        }

        /// <summary>
        /// Updates the profile information for the currently authenticated user.
        /// </summary>
        ///                 
        private static async Task<IResult> UpdateUserProfile(
            ClaimsPrincipal user,
            UserManager<AppUser> userManager,
            UserProfileUpdateModel model)
        {
            // Find the user ID from the claims.
            var userIdClaim = user.Claims.FirstOrDefault(x => x.Type == "userID" || x.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return Results.Unauthorized();
            }

            var userDetails = await userManager.FindByIdAsync(userIdClaim.Value);

            if (userDetails == null)
            {
                return Results.NotFound(new { message = "User profile not found." });
            }

            // Update user properties from the model
            userDetails.firstName = model.FirstName;
            userDetails.lastName = model.LastName;
            userDetails.MobileNo = model.MobileNo;

            var result = await userManager.UpdateAsync(userDetails);

            if (result.Succeeded)
            {
                return Results.Ok(new { message = "Profile updated successfully." });
            }
            else
            {
                return Results.BadRequest(result.Errors);
            }
        }


        private static async Task<IResult> ChangeUserPassword(
        ClaimsPrincipal claimsPrincipal,
        UserManager<AppUser> userManager,
        [FromBody] ChangePasswordModel model)
        {
            var user = await userManager.GetUserAsync(claimsPrincipal);
            if (user == null)
            {
                return Results.Unauthorized();
            }

            // --- START OF NEW VALIDATION LOGIC ---
            // Validate the new password against the configured password policies.
            var passwordValidators = userManager.PasswordValidators;
            foreach (var validator in passwordValidators)
            {
                var validationResult = await validator.ValidateAsync(userManager, user, model.NewPassword);
                if (!validationResult.Succeeded)
                {
                    // If any validator fails, return the errors immediately.
                    return Results.BadRequest(new
                    {
                        message = "The new password does not meet the security requirements.",
                        errors = validationResult.Errors
                    });
                }
            }
            // --- END OF NEW VALIDATION LOGIC ---

            // Now, proceed with the secure password change method.
            var changePasswordResult = await userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);

            if (!changePasswordResult.Succeeded)
            {
                return Results.BadRequest(new
                {
                    message = "Failed to change password. Please check your current password.",
                    errors = changePasswordResult.Errors
                });
            }

            return Results.Ok(new { message = "Password changed successfully." });
        }



    }



}
