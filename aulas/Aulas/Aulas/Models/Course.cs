namespace Aulas.Models
{
    public class Course{

        public int Id { get; set; }
        public string Name { get; set; }

        public string CurricularYear{ get; set; }

        public string Semester { get; set; }


        public ICollection<Registration> Registrations { get; set; }
        public ICollection<Student> Student { get; set; }



    }
}
