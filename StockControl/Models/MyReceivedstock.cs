using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockControl.Models
{
   public class MyReceivedstock
    {
        [Key]
        public int ProductId { get; set; }
        [Required]
        public string? Suppliername { get; set; }
        [Required]
        public string? Productname { get; set; }
        [Required]
        public Double PrevBalancereceived { get; set; }
        [Required]
        public Double Balancereceived { get; set; }
        [Required]
        public int Quantityreceived { get; set; }
        [Required]
        public DateOnly? Date { get;set; }

    }
}
