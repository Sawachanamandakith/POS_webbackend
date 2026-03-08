using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Models
{
    public class ProductModel
    {
        public string prd_product_id { get; set; }
        public string prd_product_name { get; set; }
        public string prd_barcode { get; set; }
        public string prd_unit_price { get; set; }
        public string prd_stock_qty { get; set; }
        public string prd_IsActive { get; set; }
        public string prd_unit_type { get; set; }
        public string IMAGEURL { get; set; }
        //  public int Quantity { get; set; }
        // public Decimal TotalPrice { get; set; }

    }

    public class ProductModelforInvoice
    {
        public string prd_product_name { get; set; }
        public int Quantity { get; set; }
        public Decimal TotalPrice { get; set; }
        public string prd_unit_price { get; set; }
       
    }
}