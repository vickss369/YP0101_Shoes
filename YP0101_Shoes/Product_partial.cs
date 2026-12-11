using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YP0101_Shoes
{
    public partial class Product
    {
        public bool IsDiscountMore15
        {
            get { return Discount > 15; }
        }

        public bool IsInStock
        {
            get { return ProductSize.Any(ps => ps.StockQuantity > 0); }
        }

        public int StockQuantity
        {
            get { return ProductSize.Sum(ps => ps.StockQuantity); }
        }

        public decimal FinalPrice
        {
            get { return Price * (100 - Discount) / 100; }
        }
    }
}
