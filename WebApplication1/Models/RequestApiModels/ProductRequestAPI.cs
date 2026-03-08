using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Models.RequestApiModels
{
    public class ProductRequestAPI:RequestAPI
    {
        public string prd_product_name { get; set; }
        public string prd_barcode { get; set; }
        public string prd_unit_price { get; set; }
        public string prd_stock_qty { get; set; }
        public string prd_product_id { get; set; }
        public string prd_status { get; set; }
        public string prd_unit_type { get; set; }

    }
}