namespace Aulas.Models
{
    public class Student : MyUser{

        public int StudentNumber { get; set; }

        public Decimal TuitionFee { get; set; }

        public DateTime RegistrationDate { get; set; }




        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();

       


    }
}
