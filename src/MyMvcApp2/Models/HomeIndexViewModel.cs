using MyMvcApp2.Entities;

namespace MyMvcApp2.Models
{
    public class HomeIndexViewModel
    {
        public IEnumerable<Employee> Employees { get; set; } = [];
    }
}
