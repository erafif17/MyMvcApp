using System.ComponentModel;

namespace MyMvcApp2.Entities
{
    public class Employee
    {
        public int Id { get; set; }

        [DisplayName("First Name")]
        public string FirstName { get; set; } = string.Empty;

        [DisplayName("Last Name")]
        public string LastName { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;
    }
}
