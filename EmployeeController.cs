using Microsoft.AspNetCore.Mvc;
using lab6.Models;

namespace lab6.Controllers
{
    public class EmployeeController : Controller
    {
        [HttpGet]
        public IActionResult SimpleValidation()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SimpleValidation(Employee employee)
        {
            if (ModelState.IsValid)
            {
                return Content("Thank you!");
            }
            else
            {
                return Content("Model could not be validated");
            }
        }
    }
}