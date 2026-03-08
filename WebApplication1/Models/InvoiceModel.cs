using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Models
{
    public class InvoiceModel
    {
        public string InvoiceNo { get; set; }
        public string SaleDate { get; set; }
        public string ProductName { get; set; }
        public string Quantity { get; set; }
        public string UnitPrice { get; set; }
        public string TotalPrice { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; }
       
    }
    public class PrintInvoice
    {
        public string InvoiceNo { get; set; }
        public string SaleDate { get; set; }
        public string PaymentMethod { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal CustomerPays { get; set; }   
        public decimal ChangeAmount { get; set; }
        public List<ProductModelforInvoice> Products { get; internal set; }
    }

}