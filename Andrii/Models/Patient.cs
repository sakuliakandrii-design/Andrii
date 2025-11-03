using System.ComponentModel.DataAnnotations;

namespace Andrii.wwwroot.Models
{
    public class Patient
    {
        [Key]
        public int ID_Patient { get; set; }

        [Required(ErrorMessage = "Поле 'Прізвище' є обов'язковим")]
        public string last_name { get; set; } = null!;

        [Required(ErrorMessage = "Поле 'Ім'я' є обов'язковим")]
        public string first_name { get; set; } = null!;

        [MaxLength(50)]
        public string? patronim { get; set; }

        [MaxLength(50)]
        public string? middle_name { get; set; }

        [Required]
        public DateTime birth_date { get; set; }

        [MaxLength(150)]
        public string? address { get; set; }

        [MaxLength(20)]
        public string? phone { get; set; }

        [MaxLength(20)]
        public string? passport_data { get; set; }

        [MaxLength(50)]
        public string? insurance_number { get; set; }

        public DateTime created_at { get; set; } = DateTime.UtcNow;
        public DateTime? updated_at { get; set; }

        public virtual ICollection<Visit>? Visits { get; set; }
        public virtual ICollection<Patient_procedure>? Patient_Procedures { get; set; }
    }
}
