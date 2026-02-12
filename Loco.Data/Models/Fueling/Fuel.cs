
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using static Loco.GCommon.EntityValidationConstants.Fuel;
namespace Loco.Data.Models.Fueling
{
    [Index(nameof(LocoId))]
    public class Fuel
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey(nameof(Locomotive))]
        public int LocoId { get; set; }
        public Locomotives.Locomotive Locomotive { get; set; } = null!;
        public DateTime DateUtc { get; set; } = DateTime.UtcNow;
        [Column(TypeName=Dec), Range(ValueMin, ValueMax)] public decimal InitialFuel { get; set; }
        [Column(TypeName=Dec), Range(ValueMin, ValueMax)] public decimal FinalFuel { get; set; }
        [Column(TypeName=Dec), Range(ValueMin, ValueMax)] public decimal Consumption { get; set; }
        [Column(TypeName=Dec), Range(ValueMin, ValueMax)] public decimal Refueled { get; set; }
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        [MinLength(CreatedByMinLength), MaxLength(CreatedByMaxLength)] public string? CreatedBy { get; set; }
        [MinLength(NoteMinLength), MaxLength(NoteMaxLength)] public string? Note { get; set; }
    }
}
