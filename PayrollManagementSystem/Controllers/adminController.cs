
using Microsoft.AspNetCore.Mvc;
using PayrollManagementSystem.Models;
using System.Data.SqlClient;


namespace PayrollManagementSystem.Controllers
{
    public class adminController : Controller
    {
        
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
