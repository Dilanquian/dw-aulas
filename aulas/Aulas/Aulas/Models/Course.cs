using System.ComponentModel.DataAnnotations;

namespace Aulas.Models
{
    public class Course{

      
        public int Id { get; set; }

        [Required, StringLength(30)]
        public string Name { get; set; }

        public string CurricularYear{ get; set; }

        public string Semester { get; set; }


       
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
        public ICollection<Professor> Professors { get; set; } = new List<Professor>();



    }
}
