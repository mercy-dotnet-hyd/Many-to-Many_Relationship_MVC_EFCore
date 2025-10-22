using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Many_to_Many_Relationship_MVC_EFCore.Models
{
    public class StudentCourse
    {
        [Key]
        public int StudentCourseId { get; set; }  

        // Foreign key to Student
        [Required]
        public int StudentId { get; set; }
        [ForeignKey("StudentId")]
        public Student Student { get; set; }

        // Foreign key to Course
        [Required]
        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course Course { get; set; }

        // Additional fields possible
        public DateTime EnrollmentDate { get; set; }
    }
}
