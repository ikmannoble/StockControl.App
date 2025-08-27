using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockControl.Models
{
    public class MyCustomer
    {
        [Key]
        public int CustomerId { get; set; } 
        [Required]  
        public string? CustomerName { get; set; }
        [Required]
        public string? Contact { get; set; }
        [Required]
        public string? Address { get; set; }

    }
}
