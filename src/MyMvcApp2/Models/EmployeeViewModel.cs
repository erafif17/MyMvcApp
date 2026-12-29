using System.ComponentModel;

namespace MyMvcApp2.Models
{
    public class EmployeeViewModel
    {
        public int Id { get; set; }

        [DisplayName("First Name")]
        public string FirstName { get; set; } = string.Empty;

        [DisplayName("Last Name")]
        public string LastName { get; set; } = string.Empty;

        [DisplayName("Full Name")]
        public string FullName => $"{FirstName} {LastName}".Trim();

        public string Department { get; set; } = string.Empty;
    }
}
