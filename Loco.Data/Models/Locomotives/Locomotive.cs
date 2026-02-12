
using System.ComponentModel.DataAnnotations;
С
namespace Loco.Data.Models.Locomotives
{
    [Index(nameof(Number), IsUnique = true)]
    public class Locomotive
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(LocomotiveNumberLength)]
        public string Number { get; set; } = null!;
        public LocomotiveType LocomotiveType { get; set; } = LocomotiveType.Shunter;
        public MeasuringUnits MeasuringUnit { get; set; } = MeasuringUnits.Mh;
        [Required, EmailAddress, StringLength(100)]
        public string CreatedByEmail { get; set; } = null!;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        [EmailAddress, StringLength(100)]
        public string? LastModifiedByEmail { get; set; }
        public DateTime? LastModifiedAtUtc { get; set; }
        [MinLength(NoteMinLength), MaxLength(NoteMaxLength)]
        public string? Note { get; set; }
        public ICollection<Work.ShiftWork> ShiftWorks { get; set; } = new HashSet<Work.ShiftWork>();
        public ICollection<Fueling.Fuel> Fuels { get; set; } = new HashSet<Fueling.Fuel>();
        public ICollection<History.LocomotiveHistory> History { get; set; } = new HashSet<History.LocomotiveHistory>();
    }
}
