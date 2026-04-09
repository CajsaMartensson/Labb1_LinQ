using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb1_LinQ.Models
{
    internal class OrderDetail
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        [Precision (7,2)]
        public decimal UnitPrice { get; set; }

        //Navigation property

        public Order Order { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}
