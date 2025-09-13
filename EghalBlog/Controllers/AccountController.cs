using AutoMapper;
using EghalBlog.DTO.Response;
using EghalBlog.DTO.UserDTOs;
using EghalBlog.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EghalBlog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<User> userManager;
        private readonly IMapper mapper;
        private readonly IConfiguration config;

        public AccountController(UserManager<User> _userManager, IMapper _mapper, IConfiguration _config)
        {
            userManager = _userManager;
            mapper = _mapper;
            config = _config;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterDTO userDTO)
        {
            if (ModelState.IsValid)
            {
                User user = mapper.Map<User>(userDTO);

                var result = await userManager.CreateAsync(user, userDTO.Password);
                if (result.Succeeded)
                {
                    return Ok(new GeneralResponse(true, "Your Account has been created successfully"));
                }
                else
                {
                    return BadRequest(new GeneralResponse(false, result.Errors));
                }
            }
            return BadRequest(ModelState);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginDTO userDTO)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByEmailAsync(userDTO.Email);
                if (user != null)
                {
                    var pass = await userManager.CheckPasswordAsync(user, userDTO.Password);
                    if (pass)
                    {
                        var Claims = new List<Claim>
                        {
                            new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
                            new Claim(ClaimTypes.NameIdentifier,user.Id),
                            new Claim(ClaimTypes.Email,user.Email),
                            new Claim(ClaimTypes.Name,user.Name),
                        };

                        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["JWT:SecretKey"]));

                        var signCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                        var token = new JwtSecurityToken
                            (
                                issuer: config["JWT:Issuer"],
                                claims: Claims,
                                expires: DateTime.Now.AddMonths(3),
                                signingCredentials: signCredentials
                            );

                        return Ok(new GeneralResponse(true,
                            new JwtSecurityTokenHandler().WriteToken(token)));
                    }
                }
                return BadRequest(new GeneralResponse(false, "Incorrect Email or Password"));
            }
            return BadRequest(ModelState);
        }

        [Authorize]
        [HttpPut("edit")]
        public async Task<IActionResult> EditProfile(UserEditDTO userDTO)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (userId == null)
                    return Unauthorized(new GeneralResponse(false, "Unauthorized"));

                var user = await userManager.FindByIdAsync(userId);

                if (user == null)
                    return NotFound(new GeneralResponse(false, "Not Found"));

                mapper.Map(userDTO, user);

                var result = await userManager.UpdateAsync(user);

                if (result.Succeeded)
                    return Ok(new GeneralResponse(true, "Proile Updated Successfully"));

                return BadRequest(new GeneralResponse(false, result.Errors));
            }

            return BadRequest(ModelState);
        }
    }
}
