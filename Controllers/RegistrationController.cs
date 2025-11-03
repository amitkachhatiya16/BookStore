using BookStore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;

namespace BookStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        string cs = Connect.Cstring;

        [HttpPost]
        [Route("Registration")]
        public IActionResult Register(RegistrationDto registerDto)
        {

            using (var sqlcn = new SqlConnection(cs))
            {
                sqlcn.Open();


                using (var cmd = new SqlCommand("INSERT INTO Registration" +
                    "(name, phone, email, password, role)" +
                    "VALUES (@name, @phone, @email, @password, @role)", sqlcn))
                {
                    cmd.Parameters.AddWithValue("@name", registerDto.Name);
                    cmd.Parameters.AddWithValue("@phone", registerDto.Phone);
                    cmd.Parameters.AddWithValue("@email", registerDto.Email);
                    cmd.Parameters.AddWithValue("@password", registerDto.Password);
                    cmd.Parameters.AddWithValue("@role", registerDto.Role);

                    cmd.ExecuteNonQuery();
                }
            }

            return Ok(new { Message = "Registration successful" });
        }

        [HttpGet]
        [Route("AllUsers")]
        public IActionResult GetAllUsers()
        {
            List<Registration> registrations = new List<Registration>();

            using (var sqlcn = new SqlConnection(cs))
            {
                sqlcn.Open();

                using (var cmd = new SqlCommand("select * from Registration", sqlcn))
                {
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            Registration registration = new()
                            {
                                Id = rd.GetInt32(0),
                                Name = rd.GetString(1),
                                Phone = rd.GetDecimal(2),
                                Email = rd.GetString(3),
                                Password = rd.GetString(4),
                                Role = rd.GetString(5),
                            };

                            registrations.Add(registration);

                        }
                    }
                }

            }

            return Ok(registrations);
        }

        [HttpPost]
        [Route("Login")]
        public IActionResult Login(LoginDto loginDto)
        {
            using (var sqlcn = new SqlConnection(cs))
            {
                sqlcn.Open();

                using (var cmd = new SqlCommand("SELECT * FROM Registration WHERE email = @Email AND password = @Password", sqlcn))
                {
                    cmd.Parameters.AddWithValue("@Email", loginDto.Email);
                    cmd.Parameters.AddWithValue("@Password", loginDto.Password);

                    using (var rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            var user = new
                            {
                                Id = rd.GetInt32(0),
                                Name = rd.GetString(1),
                                Phone = rd.GetDecimal(2),
                                Email = rd.GetString(3),
                                Role = rd.GetString(5)
                            };
                            return Ok(user);
                        }
                        else
                        {
                            return Unauthorized(new { Message = "Invalid email or password" });
                        }

                    }
                }
            }

        }
    }
}
