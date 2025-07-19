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
            IOptions<AppSettings> appSettings)
        {
            var user = await userManager.FindByEmailAsync(loginModel.Email);

            if (user != null && await userManager.CheckPasswordAsync(user, loginModel.password))
            {
                // CORRECT: Get roles from Identity's role store
                var roles = await userManager.GetRolesAsync(user);

                var signInKey = new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(appSettings.Value.JWTSecret)
                                );

                var claims = new List<Claim>
                {
                    new Claim("userID",user.Id.ToString()),
                };

                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddMinutes(60),
                    SigningCredentials = new SigningCredentials(
                        signInKey,
                        SecurityAlgorithms.HmacSha256Signature
                        )
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var securityToken = tokenHandler.CreateToken(tokenDescriptor);
                var token = tokenHandler.WriteToken(securityToken);

                return Results.Ok(new { token });
            }
            else
            {
                return Results.BadRequest(new { message = "Username or password is incorrect." });
            }
        }
    }
}
