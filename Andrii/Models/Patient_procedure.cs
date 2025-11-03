using Andrii.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Andrii.wwwroot.Models
{
    public class Patient_procedure
    {
        [Key]
        public int Patient_Procedure_id { get; set; }

        [ForeignKey(nameof(Procedure_catalog))]
        public int Procedure_id { get; set; }
        public virtual Procedure_catalog? Procedure_catalog { get; set; }

        [ForeignKey(nameof(Patient))]
        public int ID_Patient { get; set; }
        public virtual Patient? Patient { get; set; }

        [ForeignKey(nameof(Doctor))]
        public int? ID_Doctor { get; set; }
        public virtual Doctor? Doctor { get; set; }

        public DateTime? scheduled_datetime { get; set; }
        public DateTime? performed_datetime { get; set; }

        [Required]
        public string status { get; set; } = "scheduled"; // scheduled|performed|cancelled|no-show

        [MaxLength(500)]
        public string? notes { get; set; }

        public DateTime created_at { get; set; } = DateTime.UtcNow;
        public DateTime? updated_at { get; set; }
    }
}

