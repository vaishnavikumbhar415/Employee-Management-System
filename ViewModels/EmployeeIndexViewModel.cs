using EmployeeManagementSystem.Models;
using X.PagedList;

namespace EmployeeManagementSystem.ViewModels
{
    public class EmployeeIndexViewModel
    {
        public IPagedList<Employee> Employees { get; set; }
        public string SearchText { get; set; }
        public string SortColumn { get; set; }
        public string SortOrder { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; } = 5;
    }
}
