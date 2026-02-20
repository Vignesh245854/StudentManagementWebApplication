using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentManaementWebApplication.Models;

namespace StudentManaementWebApplication.Controllers
{
    public class AccountController : Controller
    {
        private readonly IConfiguration _configuration;

        public AccountController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Login()
        {
            return View();
        }
        //login controller
        [HttpPost]
        public IActionResult Login(User user)
        {
            string conStr = _configuration.GetConnectionString("ConnStringMVC");

            using SqlConnection con = new SqlConnection(conStr);
            string query = "SELECT * FROM users WHERE username=@u AND password=@p";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@u", user.username);
            cmd.Parameters.AddWithValue("@p", user.password);

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                HttpContext.Session.SetString("role", reader["role"].ToString());
                HttpContext.Session.SetString("username", reader["username"].ToString());

                if (reader["role"].ToString() == "Invigilator")
                    return RedirectToAction("Dashboard", "Invigilator");

                else
                    return RedirectToAction("MyRecord", "Student");
            }

            ViewBag.Error = "Invalid Login";
            return View();
        }
        //logout conroller to avoid go back
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();   
            return RedirectToAction("Login");
        }
    }
}
