using Andrii.wwwroot.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Andrii.Models
{
    public class Room
    {
        [Key]
        public int ID_Room { get; set; }

        [Required, MaxLength(10)]
        public string room_number { get; set; } = null!;

        public int floor { get; set; }

        [ForeignKey(nameof(Room_type))]
        public int ID_roomtype { get; set; }
        public virtual Room_type? Room_type { get; set; }

        [MaxLength(255)]
        public string? equipment { get; set; }

        public DateTime created_at { get; set; } = DateTime.UtcNow;
        public DateTime? updated_at { get; set; }

        public virtual ICollection<Doctor>? Doctors { get; set; }
    }
}
