using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EhkiHealth.BusinessLayer.DTO.Doctor;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using EhkiHealth.BusinessLayer.DTO.Admin;
namespace EhkiHealth.BusinessLayer.Services
{
    public class JwtService
    {
        private readonly IConfiguration _configuration;

        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateDoctorToken(DoctorDTO doctor)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier,
                    doctor.DoctorId.ToString()),

                new Claim(ClaimTypes.Name,
                    doctor.FullNameAr),

                new Claim(ClaimTypes.Email,
                    doctor.Email),

                new Claim(ClaimTypes.Role,
                    "Doctor")
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!
                )
            );

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(
                    Convert.ToDouble(
                        _configuration["Jwt:ExpireMinutes"]
                    )
                ),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }

        public string GenerateAdminToken(AdminDTO admin)
        {
            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, admin.AdminId.ToString()),
        new Claim(ClaimTypes.Name, admin.FullName),
        new Claim(ClaimTypes.Email, admin.Email),
        new Claim(ClaimTypes.Role, "Admin")
    };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!)
            );

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(
                    Convert.ToDouble(_configuration["Jwt:ExpireMinutes"])
                ),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}