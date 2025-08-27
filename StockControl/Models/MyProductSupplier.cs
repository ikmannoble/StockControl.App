using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockControl.Models
{
     public class MyProductSupplier
    {
        [Key]
        public int SupplierId { get; set; }
        [Required]
        public string? SupplierName { get; set; }
        [Required]
        public string? Contact { get; set; }
        public string? SupplierEmail { get; set; }

    }
}
