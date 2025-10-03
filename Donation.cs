using System;
using System.ComponentModel.DataAnnotations;

namespace GiftofTheGiversApp.Models
{
    public class Donation
    {
        public int DonationId { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(50)]
        public string DonationType { get; set; }   // e.g., Money, Food, Clothes

        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Now;  // default to today
    }
}
