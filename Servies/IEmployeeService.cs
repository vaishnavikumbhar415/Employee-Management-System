using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Services
{
    public interface IEmployeeService
    {
        IEnumerable<Employee> GetAllEmployees();

        Employee GetEmployeeById(int id);

        void AddEmployee(Employee employee);

        void UpdateEmployee(Employee employee);

        void DeleteEmployee(int id);

        IEnumerable<Employee> SearchEmployees(string searchText);

        IEnumerable<Employee> GetEmployeesSearchedAndSorted(string searchText, string sortColumn, string sortOrder);

        bool ValidateUser(string username, string password);
    }
}
