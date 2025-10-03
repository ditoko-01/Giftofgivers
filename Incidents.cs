using System;
using System.ComponentModel.DataAnnotations;

namespace GiftofTheGiversApp.Models
{
    public class Incident
    {
        public int IncidentId { get; set; }

        [Required]
        public string Location { get; set; }

        [Required]
        public string Description { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateReported { get; set; }

        // ✅ Add this new property
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // default value

        [Required]
        [StringLength(50)]
        public string Type { get; set; }
    }
}
