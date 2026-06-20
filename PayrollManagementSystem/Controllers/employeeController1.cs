using Microsoft.AspNetCore.Mvc;

namespace PayrollManagementSystem.Controllers
{
    public class employeeController1 : Controller
    {
        public IActionResult dashboard()
        {
            return View();
        }
    }
}
