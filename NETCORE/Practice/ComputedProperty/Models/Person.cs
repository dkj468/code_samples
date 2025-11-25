using System.ComponentModel.DataAnnotations.Schema;

namespace ComputedProperty.Models
{
    public class Person
    {
        public int Id { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string Title { get; set; }
        public DateTime Dob { get; set; }
    }
}
