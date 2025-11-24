using System.ComponentModel.DataAnnotations;

namespace SpendSmart.Models
{
    public class Expense
    {
        public int ID { get; set; }

        [Required]
        public decimal? Value { get; set; }

        [Required]
        public string? Description { get; set; }

    }
}
