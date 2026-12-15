using System.ComponentModel.DataAnnotations;

namespace EvaHelp.Models
{
    public class FoodItem
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Item Name")]
        public string ItemName { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty; // e.g., Rice & Grains, Canned Goods, Water

        [Required]
        [Range(1, 100000)]
        public int Quantity { get; set; }

        [Required]
        public string Unit { get; set; } = string.Empty; // e.g., sacks, cans, boxes, bottles

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Expiration Date")]
        public DateTime ExpirationDate { get; set; }

        [Display(Name = "Storage Location")]
        public string? StorageLocation { get; set; }

        public bool IsExpiringSoon(DateTime? referenceDate = null)
        {
            var today = (referenceDate ?? DateTime.Today).Date;
            return ExpirationDate.Date <= today.AddDays(14) && ExpirationDate.Date >= today;
        }

        public bool IsExpired(DateTime? referenceDate = null)
        {
            var today = (referenceDate ?? DateTime.Today).Date;
            return ExpirationDate.Date < today;
        }

    }
}
