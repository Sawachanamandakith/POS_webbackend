using biZTrack.Static;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using WebApplication1.Database_Layer;
using WebApplication1.Interfaces;
using WebApplication1.Models;
using WebApplication1.Models.RequestApiModels;

namespace WebApplication1.DataAccess
{

    public class DAInvoice :IInvoice
    {
        private readonly string ProcedureName = "Sale_Details";

        public Response InvoiceHeader(InoiveRequestAPI requestAPI)

        {
            Response result = new Response();
            requestAPI.ActionType = "1";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {

                    result.StatusCode = 200;
                    result.Result = "Success!!";

                }
                else
                {
                    LogHandler.WriteToLog(res.ExceptionMessage, System.Reflection.MethodBase.GetCurrentMethod().Name);
                    result.StatusCode = 500;
                    result.Result = res.ExceptionMessage;
                }
                return result;
            }
        }

        public Response AddproductToInvoice(InoiveRequestAPI requestAPI)

        {
            Response result = new Response();
            requestAPI.ActionType = "2";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {

                    result.StatusCode = 200;
                    result.Result = "Success!!";

                }
                else
                {
                    LogHandler.WriteToLog(res.ExceptionMessage, System.Reflection.MethodBase.GetCurrentMethod().Name);
                    result.StatusCode = 500;
                    result.Result = res.ExceptionMessage;
                }
                return result;
            }
        }

        public Response PrintInvoice(InoiveRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "3";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);

                if (res.ResultStatusCode == "1" && res.ResultDataTable.Rows.Count > 0)
                {
                    PrintInvoice invoice = new PrintInvoice();
                    invoice.Products = new List<ProductModelforInvoice>();

                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        // Fill invoice header only once
                        if (string.IsNullOrEmpty(invoice.InvoiceNo))
                        {
                            invoice.InvoiceNo = row["InvoiceNo"].ToString();
                            invoice.SaleDate = row["SaleDate"].ToString();
                            invoice.PaymentMethod = row["PaymentMethod"].ToString();
                            invoice.CustomerPays = Convert.ToDecimal(row["CustomerPays"]);  
                            invoice.ChangeAmount = Convert.ToDecimal(row["ChangeAmount"]);
                        }

                        ProductModelforInvoice product = new ProductModelforInvoice
                        {
                            prd_product_name = row["ProductName"].ToString(),
                            Quantity = Convert.ToInt32(row["Quantity"]),
                            prd_unit_price = row["UnitPrice"].ToString(),
                            TotalPrice = Convert.ToDecimal(row["TotalPrice"])
                        };

                        invoice.Products.Add(product);
                    }

                    // Calculate Total
                    invoice.TotalAmount = invoice.Products.Sum(x => x.TotalPrice);

                    result.StatusCode = 200;
                    result.ResultSet = invoice;
                }
                else
                {
                    LogHandler.WriteToLog(res.ExceptionMessage, System.Reflection.MethodBase.GetCurrentMethod().Name);
                    result.StatusCode = 500;
                    result.Result = res.ExceptionMessage;
                }

                return result;
            }
        }

    }
}