using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Repositories
{
    public class EmployeeRepository : Repository<Employee>, IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
            : base(context)
        {
            _context = context;
        }

        public IEnumerable<Employee> Search(string searchText)
        {
            return _context.Employees
                .Where(e =>
                    e.Name.Contains(searchText) ||
                    e.Email.Contains(searchText) ||
                    e.Department.Contains(searchText))
                .ToList();
        }

        public IEnumerable<Employee> GetSorted(string sortColumn, string sortOrder)
        {
            return ApplySort(_context.Employees.AsQueryable(), sortColumn, sortOrder).ToList();
        }

        public IEnumerable<Employee> SearchAndSort(string searchText, string sortColumn, string sortOrder)
        {
            var query = _context.Employees.AsQueryable();

            if (!string.IsNullOrEmpty(searchText))
            {
                query = query.Where(e =>
                    e.Name.Contains(searchText) ||
                    e.Email.Contains(searchText) ||
                    e.Department.Contains(searchText));
            }

            return ApplySort(query, sortColumn, sortOrder).ToList();
        }

        public User GetUserByCredentials(string username, string password)
        {
            return _context.Users
                .FirstOrDefault(u => u.Username == username && u.Password == password);
        }

        private static IQueryable<Employee> ApplySort(IQueryable<Employee> query, string sortColumn, string sortOrder)
        {
            bool descending = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);

            return sortColumn?.ToLower() switch
            {
                "email" => descending ? query.OrderByDescending(e => e.Email) : query.OrderBy(e => e.Email),
                "department" => descending ? query.OrderByDescending(e => e.Department) : query.OrderBy(e => e.Department),
                "gender" => descending ? query.OrderByDescending(e => e.Gender) : query.OrderBy(e => e.Gender),
                "dateofjoining" => descending ? query.OrderByDescending(e => e.DateOfJoining) : query.OrderBy(e => e.DateOfJoining),
                "isactive" => descending ? query.OrderByDescending(e => e.IsActive) : query.OrderBy(e => e.IsActive),
                _ => descending ? query.OrderByDescending(e => e.Name) : query.OrderBy(e => e.Name),
            };
        }
    }
}
