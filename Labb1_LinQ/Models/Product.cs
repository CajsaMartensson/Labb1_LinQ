using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb1_LinQ.Models
{
    internal class Product
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string Name { get; set; } = string.Empty;
       
        [MaxLength(50)]
        public string Description { get; set; } = string.Empty;

        [Precision(7,2)]
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public int SupplierId { get; set; }

        //navigation properties

        public Category Category { get; set; } = null!;
        public Supplier Supplier { get; set; } = null!;
    }
}
