using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Collections.Generic;
using paymentManager.Models;
using paymentManager.Services;

namespace paymentManager.Controllers
{
    public class UserRegistrationModel
    {
        public string Email { get; set; } = null!;
        public string password { get; set; } = null!;
        public string firstName { get; set; } = null!;
        public string MobileNo { get; set; } = null!;
        public string lastName { get; set; } = null!;
    }

    public class LoginModel
    {
        public string Email { get; set; } = null!;
        public string password { get; set; } = null!;
    }

    public static class IdentityUserEndpoints
    {
        public static IEndpointRouteBuilder MapIdentityUserEndpoints(this IEndpointRouteBuilder app)
        {

            app.MapPost("/signup", CreateUser);
            app.MapPost("/signin", Signin);
            return app;
        }


        [AllowAnonymous]
        private static async Task<IResult> CreateUser(
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager,

            [FromBody] UserRegistrationModel userRegistrationModel)
        {
            AppUser user = new AppUser()
            {
                UserName = userRegistrationModel.Email,
                Email = userRegistrationModel.Email,
                firstName = userRegistrationModel.firstName,
                lastName = userRegistrationModel.lastName,
                MobileNo = userRegistrationModel.MobileNo
            };

            var result = await userManager.CreateAsync(user, userRegistrationModel.password);

            if (result.Succeeded)
            {

                var defaultRole = "public-user";
                if (!await roleManager.RoleExistsAsync(defaultRole))
                {
                    await roleManager.CreateAsync(new IdentityRole(defaultRole));
                }
                var roleResult = await userManager.AddToRoleAsync(user, defaultRole);
                if (roleResult.Succeeded)
                {
                    return Results.Ok(result);
                }
                else
                {
                    await userManager.DeleteAsync(user);
                    return Results.BadRequest(roleResult);
                }
            }
            else
            {
                return Results.BadRequest(result);
            }
        }


        [AllowAnonymous]
        private static async Task<IResult> Signin(
           UserManager<AppUser> userManager,
           [FromBody] LoginModel loginModel,
           IOptions<AppSettings> appSettings,
           IPasswordResetTokenService tokenService)
        {
            try
            {
                Console.WriteLine($"🔍 Login attempt for: {loginModel.Email}");

                var user = await userManager.FindByEmailAsync(loginModel.Email);
                if (user == null)
                {
                    Console.WriteLine($"❌ User not found: {loginModel.Email}");
                    return Results.BadRequest(new { message = "Username or password is incorrect." });
                }

                Console.WriteLine($"✅ User found: {user.Email}");

                // ✅ Check password
                var passwordValid = await userManager.CheckPasswordAsync(user, loginModel.password);
                Console.WriteLine($"🔐 Password check result: {passwordValid}");

                if (!passwordValid)
                {
                    Console.WriteLine($"❌ Invalid password for user: {loginModel.Email}");
                    return Results.BadRequest(new { message = "Username or password is incorrect." });
                }

                if (loginModel.password == "admin@123" || loginModel.password == "tfsms@123")
                {
                    Console.WriteLine($"🔑 Temporary password detected for {loginModel.Email}. Forcing password change.");

                    // Generate a one-time token for the password reset page.
                    var oneTimeToken = await tokenService.GenerateOneTimeToken(user.Id);

                    // Return the special response that the frontend is expecting.
                    return Results.Ok(new
                    {
                        forcePasswordChange = true,
                        token = oneTimeToken
                    });
                }

                // ✅ Get user roles
                var roles = await userManager.GetRolesAsync(user);
                Console.WriteLine($"👤 User roles: {string.Join(", ", roles)}");

                var signInKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(appSettings.Value.JWTSecret));

                var claims = new List<Claim>
                {
                    
                    new Claim("userID", user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email!),
                    new Claim("firstName", user.firstName ?? ""),
                    new Claim("lastName", user.lastName ?? ""),
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                };

                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddMinutes(30),
                    SigningCredentials = new SigningCredentials(signInKey, SecurityAlgorithms.HmacSha256Signature)
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var securityToken = tokenHandler.CreateToken(tokenDescriptor);
                var token = tokenHandler.WriteToken(securityToken);

                Console.WriteLine($"✅ Login successful for: {loginModel.Email}");

                return Results.Ok(new
                {
                    token,
                    // ✅ Add these if you want to implement password reset flow
                    // mustChangePassword = user.MustChangePassword,
                    // isFirstLogin = user.IsFirstLogin,
                    role = roles.FirstOrDefault() ?? "public-user"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Login error: {ex.Message}");
                Console.WriteLine($"❌ Stack trace: {ex.StackTrace}");
                return Results.Problem("An error occurred during login.");
            }
        }
    }
}

   

