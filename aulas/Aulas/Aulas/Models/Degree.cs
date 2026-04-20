using System.ComponentModel.DataAnnotations;

namespace Aulas.Models
{
    public class Degree{

        

        public int Id { get; set; }


        [Required, StringLength(100)]
        public string Name { get; set; }

        [StringLength(100)]
        public string Logotype { get; set; }


        public ICollection<Course> Courses { get; set; } = new List<Course>();
        public ICollection<Student> Students { get; set; } = new List<Student>();



    }
}
