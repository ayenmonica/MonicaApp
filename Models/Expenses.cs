using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SpendWebApplication.Models
{
    public class Expenses
    {
        public int Id { get; set; }

       
        public decimal Value { get; set; }

        [Required]
        public string? Description { get; set; } 
    }
}

