using System.ComponentModel.DataAnnotations;

namespace Test_View.Models
{
    public class Course{
        [Key]
        public int ID { get; set; }
        public string? Name { get; set; }

        public List<StudentCourses>? StudentsCourses { get; set; }
    }
}
