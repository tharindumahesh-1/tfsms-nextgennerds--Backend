using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using paymentManager.Models; // Ensure this is present to reference UserProfileDto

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

    // REMOVED: UserProfileDto definition is now in userAuth/Models/UserProfileDto.cs
    // public class UserProfileDto { ... }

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
    }
}
