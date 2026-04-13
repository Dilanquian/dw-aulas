namespace Aulas.Models
{
    public class Degree{

        

        public int Id { get; set; }


        public string Name { get; set; }

        public string Logotype { get; set; }


        public ICollection<Course> Courses { get; set; }
        public ICollection<Student> Students { get; set; }



    }
}
