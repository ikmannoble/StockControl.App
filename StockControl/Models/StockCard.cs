using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockControl.Models
{
    public class StockCard
    {
        [Key]
        public int ProductId { get; set; }
        [Required]
        public string? Customername { get; set; }
        [Required]
        public string? Suppliername { get; set; }
        [Required]
        public string? Productname { get; set; }
        [Required]
        public string? WaybillNo { get; set; }
        [Required]
        public string? LpoNo { get; set; }

        [Required]
        public int? Quantityissued { get; set; }
        [Required]         
        public int Quantityreceived { get; set; }
        [Required]
        public int? Balance { get; set; }

        [Required]
        public DateOnly? Date { get; set; }
        
    }
}
