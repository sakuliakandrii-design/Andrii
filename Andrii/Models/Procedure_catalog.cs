using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Andrii.wwwroot.Models
{
    public class Procedure_catalog
    {
        [Key]
        public int Procedure_id { get; set; }

        [Required, MaxLength(100)]
        public string name { get; set; } = null!;

        [MaxLength(255)]
        public string? description { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal cost { get; set; }

        public int duration_minutes { get; set; }

        public DateTime created_at { get; set; } = DateTime.UtcNow;
        public DateTime? updated_at { get; set; }

      
        public virtual ICollection<Patient_procedure>? Patient_Procedure { get; set; }
    }
}
