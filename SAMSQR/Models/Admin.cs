using System.ComponentModel.DataAnnotations;

namespace SAMSQR.Models
{
    public class Admin
    {
        [Key]
        public int AdminId { get; set; }
        [MaxLength(50)]
        public string Name { get; set; }
    }
}
