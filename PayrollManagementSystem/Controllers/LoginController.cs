using Microsoft.AspNetCore.Mvc;
using PayrollManagementSystem.Models;
using System.Data.SqlClient;

namespace PayrollManagementSystem.Controllers
{
    public class LoginController : Controller
    {
        payrolldb db = new payrolldb();

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Index(LoginModel model)
        {
            var user = db.LoginCheck(model);

            if (user != null)
            {
                if (user.UserType == "admin")
                {
                    return RedirectToAction(
                        "Dashboard",
                        "admin");
                }

                return RedirectToAction(
                    "dashboard",
                    "employee");
            }

            ViewBag.Message =
                "Invalid Username or Password";

            return View();
        }
    }
}

