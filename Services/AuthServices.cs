using Microsoft.IdentityModel.Tokens;
using MySql.Data.MySqlClient;
using Server.Data;
using Server.Models;
using System.Configuration;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Server.Services
{
    public class AuthServices
    {
        private readonly Dbconnection _connectionstring;
        private readonly IConfiguration _configuration;
        public AuthServices(Dbconnection connectionstring,IConfiguration configuration)
        {
            _connectionstring = connectionstring;
            _configuration = configuration;
        }

        public async Task<Loginresponse> LoginAsync( string username, string password)
        {
            using (var connection = new MySqlConnection(_connectionstring.GetConnection()))
            {
                await connection.OpenAsync();
                var sql = @"Select *FROM tbluser where username = @Username and password = @Password and isactive = true";
                using (var command = new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("username", username);
                    command.Parameters.AddWithValue("password", password);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            var user = new LoginClass
                             {
                                userid = reader.GetInt32("userid"),
                                Username = reader.GetString("username"),
                                Email = reader.GetString("email"),
                                Password = reader.GetString("password"),
                                fname = reader.GetString("fname"),
                                lastname = reader.GetString("lastname"),
                                isactive = reader.GetBoolean("isactive"),
                                createdat = reader.GetDateTime("createdat")
                            };
                             var token = GenerateJwtToken(user);
                            return new Loginresponse
                            {
                                success = true,
                                message = "Login succesful",
                                loginclass = user,
                                Token = token
                            };
                        }
                    }
                }
                return new Loginresponse
                {
                    success = false,
                    message = "INVALID"
                };
            }
        }


        private string GenerateJwtToken(LoginClass user)
        {
            var jwtKey = _configuration["jwt:Key"];
            var jwtissuer = _configuration["Jwt:issuer"];
            var jwtaudience = _configuration["Jwt:audience"];
            var ExpiryMintues = int.Parse(_configuration["jwt:ExpiryMintues"]);


            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier,user.userid.ToString()),
                new Claim(ClaimTypes.Name,user.Username),
                new Claim(ClaimTypes.Email,user.Email),
                new Claim("fname",user.fname),
                new Claim("Lastname",user.lastname),
                new Claim("Userid",user.userid.ToString()),
            };

            var token = new JwtSecurityToken(
                issuer: jwtissuer,
                audience: jwtaudience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(ExpiryMintues),
                signingCredentials: credentials);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
