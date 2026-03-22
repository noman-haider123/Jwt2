using FirstProject.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FirstProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ContactDbContext _contactDbContext;
        private readonly IPasswordHasher<Register> _passwHasher;
        public AuthController(ContactDbContext contactDbContext,IPasswordHasher<Register> passwordHasher)
        {
            _contactDbContext = contactDbContext;
            _passwHasher = passwordHasher;
        }
        [HttpPost("register")]
        public async Task<ActionResult<Register>> Register(Register register)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existingdata = await _contactDbContext.Registers.FirstOrDefaultAsync(x => x.Email == register.Email);
            if(existingdata != null)
            {
                return BadRequest(new
                {
                    message = "Email Alreaday Exists"
                });
            }
            var registers = new Register
            {
                Name = register.Name,
                Email = register.Email,
            };
            registers.Password = _passwHasher.HashPassword(registers, register.Password);
            await _contactDbContext.Registers.AddAsync(registers);
            await _contactDbContext.SaveChangesAsync();
            return Ok(new {
                message = "Register Successfully!",
               data = new {
                  registers.Name,
                  registers.Email,
               }
            });
        }
        [HttpPost("login")]
        public async Task<ActionResult<Login>> Login(Login login)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var auth = await _contactDbContext.Registers.FirstOrDefaultAsync(e => e.Email == login.Email);
            if (auth == null) {

                return Unauthorized(new
                {
                    message = "Invalid Email or Password!",
                    data = auth
                });
            }
            var auth2 = _passwHasher.VerifyHashedPassword(auth,auth.Password,login.Password);
            if(auth2 == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new
                {
                    message = "Invalid Email or Password!",
                    data = auth
                });
            }
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("My_Secret_key_123456789445613548547878974654654648"));
            var credentials = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
            var claim = new[]
            {
                new Claim(ClaimTypes.Name,auth.Name),
                new Claim(ClaimTypes.Email,auth.Email)
            };
            var token = new JwtSecurityToken(
                 claims: claim,
                 signingCredentials: credentials,
                 expires: DateTime.Now.AddMinutes(60)
            );
            var jwt = new JwtSecurityTokenHandler().WriteToken(token);
            return Ok(new
            {
                message = "Login Successfully!",
                data = new
                {
                    auth.Name,
                    auth.Email,
                },
                token = jwt
            });
        }
    }
}
