using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Many_to_Many_Relationship_MVC_EFCore.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        public string Name { get; set; }

        // Navigation property to join entity
        public ICollection<StudentCourse> StudentCourses { get; set; }
    }

}
