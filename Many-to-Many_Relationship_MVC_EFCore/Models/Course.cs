using System.ComponentModel.DataAnnotations;

namespace Many_to_Many_Relationship_MVC_EFCore.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        public string Title { get; set; }

        // Navigation property to join entity
        public ICollection<StudentCourse> StudentCourses { get; set; }
    }
}
