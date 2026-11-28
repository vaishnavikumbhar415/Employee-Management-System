using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Repositories
{
    public interface IEmployeeRepository : IRepository<Employee>
    {
        IEnumerable<Employee> Search(string searchText);

        IEnumerable<Employee> GetSorted(string sortColumn, string sortOrder);

        IEnumerable<Employee> SearchAndSort(string searchText, string sortColumn, string sortOrder);

        User GetUserByCredentials(string username, string password);
    }
}
