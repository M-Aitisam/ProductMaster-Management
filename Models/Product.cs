using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public int SubCategoryID { get; set; }
        public int BrandID { get; set; }
        public string? ProductName { get; set; }
        public string? Description { get; set; }
        public double Price { get; set; }
        public string? ImagePath { get; set; }
    }

}
