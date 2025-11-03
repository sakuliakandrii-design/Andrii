using Andrii.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Andrii.wwwroot.Models
{
    public class Visit
    {
        [Key]
        public int ID_Visit { get; set; }

        [ForeignKey(nameof(Patient))]
        public int ID_Patient { get; set; }
        public virtual Patient? Patient { get; set; }

        [ForeignKey(nameof(Doctor))]
        public int? ID_Doctor { get; set; }
        public virtual Doctor? Doctor { get; set; }

        [Required]
        public DateTime visit_date { get; set; }

        [MaxLength(1000)]
        public string? recommendations { get; set; }

        [MaxLength(1000)]
        public string? result { get; set; }

        public DateTime created_at { get; set; } = DateTime.UtcNow;
        public DateTime? updated_at { get; set; }

        public virtual ICollection<Diagnosis>? Diagnoses { get; set; }
    }
}
