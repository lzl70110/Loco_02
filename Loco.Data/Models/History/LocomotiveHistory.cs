
using System.ComponentModel.DataAnnotations;
namespace Loco.Data.Models.History
{
    public class LocomotiveHistory
    {
        public int Id { get; set; }
        public int LocomotiveId { get; set; }
        public Locomotives.Locomotive Locomotive { get; set; } = null!;
        [Required, EmailAddress]
        public string ActorEmail { get; set; } = null!;
        [Required]
        public string Action { get; set; } = null!;
        public DateTime ActionAtUtc { get; set; } = DateTime.UtcNow;
        [StringLength(1000)]
        public string? EditNote { get; set; }
    }
}
