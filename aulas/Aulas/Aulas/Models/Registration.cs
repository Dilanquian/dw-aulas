using System.ComponentModel.DataAnnotations;

namespace Aulas.Models
{
    public class Registration
    {
        [Key] // Opcional se o nome for apenas 'Id'
        public int Id { get; set; }

        // Suas outras propriedades (Nome, Email, etc)
        public string Name { get; set; }
    }
}