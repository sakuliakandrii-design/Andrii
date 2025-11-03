using Andrii.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Andrii.wwwroot.Models
{
    public class WorkScheldue
    {
        [Key]
        public int ID_Schedule { get; set; }

        [ForeignKey(nameof(Doctor))]
        public int ID_Doctor { get; set; }
        public virtual Doctor? Doctor { get; set; }

        public byte week_day { get; set; } 

        [MaxLength(20)]
        public string? shift { get; set; }

        public TimeSpan start_time { get; set; }
        public TimeSpan end_time { get; set; }

        public DateTime created_at { get; set; } = DateTime.UtcNow;
        public DateTime? updated_at { get; set; }
    }
}
