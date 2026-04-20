namespace Aulas.Models
{
    public class Professor : MyUser{


        public ICollection<Course> Courses { get; set; }

    }
}
