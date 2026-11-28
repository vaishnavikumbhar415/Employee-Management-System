using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;
using EmployeeManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using X.PagedList.Extensions;

namespace EmployeeManagementSystem.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private const int DefaultPageSize = 5;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public IActionResult Index(string searchText, string sortColumn, string sortOrder, int page = 1)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            // Toggle sort order for re-click
            ViewBag.CurrentSortOrder = sortOrder;
            ViewBag.NameSortParam = (sortColumn == "Name" && sortOrder == "asc") ? "desc" : "asc";
            ViewBag.EmailSortParam = (sortColumn == "Email" && sortOrder == "asc") ? "desc" : "asc";
            ViewBag.DeptSortParam = (sortColumn == "Department" && sortOrder == "asc") ? "desc" : "asc";
            ViewBag.DateSortParam = (sortColumn == "DateOfJoining" && sortOrder == "asc") ? "desc" : "asc";
            ViewBag.CurrentUser = HttpContext.Session.GetString("Username");

            var employees = _employeeService.GetEmployeesSearchedAndSorted(searchText, sortColumn, sortOrder);

            var viewModel = new EmployeeIndexViewModel
            {
                Employees = employees.ToPagedList(page, DefaultPageSize),
                SearchText = searchText,
                SortColumn = sortColumn,
                SortOrder = sortOrder,
                CurrentPage = page,
                PageSize = DefaultPageSize
            };

            return View(viewModel);
        }

        public IActionResult Details(int id)
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Login", "Account");

            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null) return NotFound();

            return View(employee);
        }

        public IActionResult Create()
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Login", "Account");
            return View(new Employee { DateOfJoining = DateTime.Today, IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee employee)
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                _employeeService.AddEmployee(employee);
                TempData["SuccessMessage"] = $"Employee '{employee.Name}' added successfully.";
                return RedirectToAction(nameof(Index));
            }

            return View(employee);
        }

        public IActionResult Edit(int id)
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Login", "Account");

            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null) return NotFound();

            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Employee employee)
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                _employeeService.UpdateEmployee(employee);
                TempData["SuccessMessage"] = $"Employee '{employee.Name}' updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            return View(employee);
        }

        public IActionResult Delete(int id)
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Login", "Account");

            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null) return NotFound();

            return View(employee);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Login", "Account");

            var employee = _employeeService.GetEmployeeById(id);
            if (employee != null)
            {
                _employeeService.DeleteEmployee(id);
                TempData["SuccessMessage"] = $"Employee '{employee.Name}' deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool IsUserLoggedIn()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("Username"));
        }
    }
}
