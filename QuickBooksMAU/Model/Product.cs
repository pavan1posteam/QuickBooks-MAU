using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuickBooksMAU.Model
{
    public class Product
    {
        public int StoreId { get; set; }
        public string Upc { get; set; }
        public Int32 Qty { get; set; }
        public string Sku { get; set; }
        public Int32 Pack { get; set; }
        public string uom { get; set; }
        public string StoreProductName { get; set; }
        public string StoreDescription { get; set; }
        //public string CategoryName { get; set; }
        public decimal Price { get; set; }
        public decimal SPrice { get; set; }
        public string Start { get; set; }
        public string End { get; set; }
        public decimal Tax { get; set; }
        public string altupc1 { get; set; }
        public string altupc2 { get; set; }
        public string altupc3 { get; set; }
        public string altupc4 { get; set; }
        public string altupc5 { get; set; }
    }
    public class FullProduct
    {
    }
}
