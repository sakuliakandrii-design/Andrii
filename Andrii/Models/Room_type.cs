using Andrii.Models;
using System.ComponentModel.DataAnnotations;

namespace Andrii.wwwroot.Models
{
    public class Room_type
    {
        [Key]
        public int ID_roomtype { get; set; }

        [Required, MaxLength(50)]
        public string type_name { get; set; } = null!;

        [MaxLength(255)]
        public string? description { get; set; }

        public DateTime created_at { get; set; } = DateTime.UtcNow;

        public DateTime? updated_at { get; set; }

        public virtual ICollection<Room>? Rooms { get; set; }
    }
}
