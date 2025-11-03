using Andrii.wwwroot.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Andrii.Models
{
    public class Doctor
    {
        [Key]
        public int ID_Doctor { get; set; }

        [Required, MaxLength(50)]
        public string last_name { get; set; } = null!;

        [Required, MaxLength(50)]
        public string first_name { get; set; } = null!;

        [MaxLength(50)]
        public string? patronim { get; set; }

        [MaxLength(100)]
        public string? specialization { get; set; }

        [MaxLength(50)]
        public string? category { get; set; }

       
        [ForeignKey(nameof(Room))]
        public int? ID_Room { get; set; }
        public virtual Room? Room { get; set; }

        [MaxLength(20)]
        public string? workphone { get; set; }

        public DateTime created_at { get; set; } = DateTime.UtcNow;
        public DateTime? updated_at { get; set; }

        public virtual ICollection<Visit>? Visits { get; set; }
        public virtual ICollection<WorkScheldue>? WorkSchedules { get; set; }
        public virtual ICollection<Patient_procedure>? Patient_Procedures { get; set; }
    }
}
