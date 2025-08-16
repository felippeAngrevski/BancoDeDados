using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Test_View.Models
{
    [PrimaryKey(nameof(StudentID), nameof(CourseID))]
    public class StudentCourses{

        //estudante
        public int StudentID { get; set; }

        [ForeignKey(nameof(StudentID))]
        public Student? Student { get; set; }  //Property Navigations



        //curso
        public int CourseID { get; set; }

        [ForeignKey(nameof(StudentID))]
        public Course? Course { get; set; }  //Property Navigations
    }
}
