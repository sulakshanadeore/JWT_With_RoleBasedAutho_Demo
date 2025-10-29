using JWT_With_RoleBasedAutho_Demo.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JWT_With_RoleBasedAutho_Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly SchoolContext _schoolcontext;
        private readonly IConfiguration _config;

        public AuthController(SchoolContext context, IConfiguration config)
        {
                
            _schoolcontext = context;
            _config = config;   
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register(User user)
        {

            if (await _schoolcontext.Users.AnyAsync(u=>u.UserName==user.UserName))
            {
                return BadRequest("Username already exists");  
            }
            _schoolcontext.Users.Add(user); 
           await _schoolcontext.SaveChangesAsync(); 
            return Ok("User Registered Successfully");
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(UserDTO dtouser)
        { 
        var user=await _schoolcontext.Users.FirstOrDefaultAsync(u=>u.UserName==dtouser.UserName && u.Password==dtouser.Password);
            if (user == null)
             return Unauthorized("Invalid Credentials");
                 var token = GenerateJwtToken(user);
            return Ok(new { token });


        }

        private string GenerateJwtToken(User validUser)
        {
            var userclaims = new[]
            {
                new Claim(ClaimTypes.Name,validUser.UserName),
                new Claim(ClaimTypes.Role,validUser.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: userclaims,
                expires: DateTime.Now.AddMinutes(20),
                signingCredentials: credentials
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
           
        }
    }
}
