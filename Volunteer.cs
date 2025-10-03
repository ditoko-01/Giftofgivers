using System.ComponentModel.DataAnnotations;

namespace GiftofTheGiversApp.Models
{
    public class Volunteer
    {
        [Key]
        public int VolunteerId { get; set; }
        public string UserId { get; set; }
        public string Task { get; set; }
        public string Schedule { get; set; }
        public string Status { get; set; }
    }
}
