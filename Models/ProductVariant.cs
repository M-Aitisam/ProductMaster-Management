using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models
{
    public class ProductVariant
    {
        public int VariantID { get; set; }
        public int ProductID { get; set; }
        public string? VariantName { get; set; }
        public string? VariantValue { get; set; }
    }

}
