using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace StockControl.Models
{
   public class Myissuedstock
    {
        [Key]
        public int ProductId { get; set; }
        [Required]
        public string? Customername { get; set; }
        [Required]
        public string? Productname { get; set; }
        [Required]
        public int? Balanceissued { get; set; }
        [Required]
        public int? Quantityissued { get; set; }
        [Required]
        public DateOnly? Date { get; set; }
        [Required]
        public string? WaybillNo { get; set; }
        [Required]
        public string? GitNumber { get; set; }
            
   }

}
