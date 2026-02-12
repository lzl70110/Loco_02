
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Loco.GCommon.Enums;
using static Loco.GCommon.EntityValidationConstants.ShiftWork;
namespace Loco.Data.Models.Work
{
    [Index(nameof(LocoId))]
    public class ShiftWork
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [ForeignKey(nameof(Locomotive))]
        public int LocoId { get; set; }
        public Locomotives.Locomotive Locomotive { get; set; } = null!;
        public DateTime DateUtc { get; set; } = DateTime.UtcNow;
        public Shift Shift { get; set; } = Shift.Day;
        [Required, Column(TypeName=Dec), Range(ValueMin, ValueMax)]
        public decimal InitialValue { get; set; }
        [Required, Column(TypeName=Dec), Range(ValueMin, ValueMax)]
        public decimal FinalValue { get; set; }
        [Required, Column(TypeName=Dec), Range(ValueMin, ValueMax)]
        public decimal Amount { get; set; }
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        [MinLength(CreatedByMinLength), MaxLength(CreatedByMaxLength)]
        public string? CreatedBy { get; set; }
        [MinLength(NoteMinLength), MaxLength(NoteMaxLength)]
        public string? Note { get; set; }
    }
}
