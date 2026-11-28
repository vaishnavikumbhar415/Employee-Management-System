using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Repositories;

namespace EmployeeManagementSystem.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public IEnumerable<Employee> GetAllEmployees()
        {
            return _employeeRepository.GetAll();
        }

        public Employee GetEmployeeById(int id)
        {
            return _employeeRepository.GetById(id);
        }

        public void AddEmployee(Employee employee)
        {
            _employeeRepository.Insert(employee);
            _employeeRepository.Save();
        }

        public void UpdateEmployee(Employee employee)
        {
            _employeeRepository.Update(employee);
            _employeeRepository.Save();
        }

        public void DeleteEmployee(int id)
        {
            _employeeRepository.Delete(id);
            _employeeRepository.Save();
        }

        public IEnumerable<Employee> SearchEmployees(string searchText)
        {
            return _employeeRepository.Search(searchText);
        }

        public IEnumerable<Employee> GetEmployeesSearchedAndSorted(string searchText, string sortColumn, string sortOrder)
        {
            return _employeeRepository.SearchAndSort(searchText, sortColumn, sortOrder);
        }

        public bool ValidateUser(string username, string password)
        {
            return _employeeRepository.GetUserByCredentials(username, password) != null;
        }
    }
}
