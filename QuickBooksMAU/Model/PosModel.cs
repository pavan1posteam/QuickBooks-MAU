using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuickBooksMAU.Model
{
    public class PosTaxModel {
        public string TaxCategory { get; set; }
        public string POSTaxCodeListID { get; set; }
        public string POSTaxCode { get; set; }
        public decimal TaxPercent { get; set; }
    
    
    }
    public class clscategories {
        public bool Select { get; set; }
        public string CategoryName { get; set; }
        public string CategoryId { get; set; }
        public string TaxCode { get; set; }
    
    }
    public class PosCategoryModel {
        public string CategoryName { get; set; }
        public string CategoryId { get; set; }
        public string TaxCode { get; set; }
    }

   public class POSProductModel
   {
       public string StoreProductName { get; set; }
       public string StoreDescription { get; set; }
       public string Upc { get; set; }
       public string TaxCode { get; set; }
       public string Sku { get; set; }
       public decimal Price { get; set; }
       public string SalePrice { get; set; }
       public bool IsWebItem { get; set; }
       public string Size { get; set; }
       public string Weight { get; set; }
       public string WebPrice { get; set; }
       public string Pack { get; set; }
       public string Category { get; set; }
       public string CategoryId { get; set; }
       public string QuantityOnHandstr { get; set; }
       public string QuantityOnHand { get; set; }
   
   }
}
