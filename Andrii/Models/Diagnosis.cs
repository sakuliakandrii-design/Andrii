using Andrii.wwwroot.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Andrii.Models
{
    public class Diagnosis
    {
        [Key]
        public int ID_Diagnosis { get; set; }

        [Required, MaxLength(100)]
        public string name { get; set; } = null!;

        [MaxLength(255)]
        public string? description { get; set; }

        [ForeignKey(nameof(Visit))]
        public int ID_Visit { get; set; }
        public virtual Visit? Visit { get; set; }

        public DateTime created_at { get; set; } = DateTime.UtcNow;
        public DateTime? updated_at { get; set; }
    }
}
