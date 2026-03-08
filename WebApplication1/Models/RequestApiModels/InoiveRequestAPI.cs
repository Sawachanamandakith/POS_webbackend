using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Models.RequestApiModels
{
    public class InoiveRequestAPI:RequestAPI
    {
        public string sal_invoice_no { get; set; }
        public string sal_payment_method { get; set; }
        public string sal_product_id { get; set; }
        public string sal_quantity { get; set; }
        public string sal_customer_pays { get; set; } 
        public string sal_change_amount { get; set; }

    }
}