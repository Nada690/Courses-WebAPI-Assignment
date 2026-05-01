using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseApi.Models
{
    public class Course
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Required]
        [StringLength(50)]
        public string Crs_name { get; set; } = string.Empty;

        [StringLength(150)]
        public string? Crs_desc { get; set; }

        public int? Duration { get; set; }
    }
}
