using Microsoft.AspNetCore.Mvc;
using PayrollManagementSystem.Models;
using System.Data;
using System.Data.SqlClient;

namespace PayrollManagementSystem.Controllers
{
    public class DepartmentController : Controller
    {
        payrolldb db = new payrolldb();

        public IActionResult Index()
        {
            ViewBag.Departments =
                db.GetDepartments();

            return View();
        }

        [HttpPost]
        public IActionResult Index(
            DepartmentModel obj)
        {
            if (obj.DepartmentId == 0)
            {
                db.InsertDepartment(obj);
            }
            else
            {
                db.UpdateDepartment(obj);
            }

            return RedirectToAction(
                "Index");
        }

        public IActionResult Edit(int id)
        {
            DepartmentModel obj =
                db.GetDepartmentById(id);

            ViewBag.Departments =
                db.GetDepartments();

            return View(
                "Index",
                obj);
        }

        public IActionResult Delete(int id)
        {
            db.DeleteDepartment(id);

            return RedirectToAction(
                "Index");
        }
    }
}
