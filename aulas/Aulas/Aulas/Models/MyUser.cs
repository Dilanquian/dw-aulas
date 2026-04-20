using System.ComponentModel.DataAnnotations;

namespace Aulas.Models
{
    public class MyUser{
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; }

        public string BirthDate { get; set; }

        public string CellPhone { get; set; }

        [StringLength(50)]
        public string UserID { get; set; }



    }
}
