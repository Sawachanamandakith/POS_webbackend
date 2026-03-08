using biZTrack.Static;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using WebApplication1.Database_Layer;
using WebApplication1.Interfaces;
using WebApplication1.Models;
using WebApplication1.Models.RequestApiModels;

namespace WebApplication1.DataAccess
{
    public class DAProduct : IProduct
    {
        private readonly string ProcedureName = "Product_Details";
        //public Response AddProduct(ProductRequestAPI requestAPI)

        //{
        //    Response result = new Response();
        //    requestAPI.ActionType = "3";

        //    using (var dbConnect = new DBconnect())
        //    {
        //        ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
        //        if (res.ResultStatusCode == "1")
        //        {
        //            result.StatusCode = 200;
        //            result.Result = "Success!!";
        //            result.ResultSet = new { ProductCode = res.P_PROCODE };
        //        }
        //        else
        //        {
        //            LogHandler.WriteToLog(res.ExceptionMessage, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //            result.StatusCode = 500;
        //            result.Result = res.ExceptionMessage;
        //        }
        //    }
        //    return result;
        //}
        public Response AddProduct(ProductRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "3";

            // Convert grams to kg if needed
            ConvertStockToKgIfNeeded(requestAPI);

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    result.StatusCode = 200;
                    result.Result = "Success!!";
                    result.ResultSet = new { ProductCode = res.P_PROCODE };
                }
                else
                {
                    LogHandler.WriteToLog(res.ExceptionMessage, System.Reflection.MethodBase.GetCurrentMethod().Name);
                    result.StatusCode = 500;
                    result.Result = res.ExceptionMessage;
                }
            }
            return result;
        }
        private void ConvertStockToKgIfNeeded(ProductRequestAPI requestAPI)
        {
            if (!string.IsNullOrEmpty(requestAPI.prd_stock_qty) && requestAPI.prd_unit_type == "KG")
            {
                if (double.TryParse(requestAPI.prd_stock_qty, out double qtyInGrams))
                {
                    requestAPI.prd_stock_qty = (qtyInGrams / 1000).ToString(); // 500g → 0.5 kg
                }
            }
        }


        public Response UpdateProduct(ProductRequestAPI requestAPI)

        {
            Response result = new Response();
            requestAPI.ActionType = "4";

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
        //public Response UpdateProductImage(int productId, HttpPostedFileBase file)
        //{
        //    Response result = new Response();

        //    try
        //    {
        //        if (file != null && file.ContentLength > 0)
        //        {
        //            var fileName = productId + Path.GetExtension(file.FileName);
        //            var path = Path.Combine(HttpContext.Current.Server.MapPath("~/Images/Products/"), fileName);
        //            file.SaveAs(path);

        //            result.StatusCode = 200;
        //            result.Result = "Product image updated successfully";
        //        }
        //        else
        //        {
        //            result.StatusCode = 400;
        //            result.Result = "No file uploaded";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.StatusCode = 500;
        //        result.Result = ex.Message;
        //    }

        //    return result;
        //}
        public Response UpdateProductImage(int productId, HttpPostedFileBase file)
        {
            Response result = new Response();

            // Your desired folder path
            string folderPath = @"C:\Users\LENOVO\OneDrive\Desktop\new_pos\image";

            try
            {
                if (file != null && file.ContentLength > 0)
                {
                    // Ensure the folder exists
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    // Build file name and full path
                    var fileName = productId + Path.GetExtension(file.FileName);
                    var path = Path.Combine(folderPath, fileName);

                    // Save the uploaded file
                    file.SaveAs(path);

                    result.StatusCode = 200;
                    result.Result = "Product image updated successfully";
                }
                else
                {
                    result.StatusCode = 400;
                    result.Result = "No file uploaded";
                }
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Result = ex.Message;
            }

            return result;
        }
        public Response UpdateProductStatus(ProductRequestAPI requestAPI)

        {
            Response result = new Response();
            requestAPI.ActionType = "5";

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


        public Response UpdateProductStock(ProductRequestAPI requestAPI)

        {
            Response result = new Response();
            requestAPI.ActionType = "6";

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

        //public Response ReduceProductStock(ProductRequestAPI requestAPI)

        //{
        //    Response result = new Response();
        //    requestAPI.ActionType = "7";

        //    using (var dbConnect = new DBconnect())
        //    {
        //        ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
        //        if (res.ResultStatusCode == "1")
        //        {

        //            result.StatusCode = 200;
        //            result.Result = "Success!!";

        //        }
        //        else
        //        {
        //            LogHandler.WriteToLog(res.ExceptionMessage, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //            result.StatusCode = 500;
        //            result.Result = res.ExceptionMessage;
        //        }
        //        return result;
        //    }
        //}
        public Response ReduceProductStock(ProductRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "7";

            // ✅ ADD THIS: Convert grams to kg before reducing stock
            ConvertStockToKgIfNeeded(requestAPI);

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
                    LogHandler.WriteToLog(res.ExceptionMessage,
                        System.Reflection.MethodBase.GetCurrentMethod().Name);
                    result.StatusCode = 500;
                    result.Result = res.ExceptionMessage;
                }
                return result;
            }
        }

        public Response GetAllProduct(ProductRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "1";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<ProductModel> clientList = new List<ProductModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        ProductModel client = new ProductModel
                        {

                            prd_product_id = row["ProductId"].ToString(),
                            prd_product_name = row["ProductName"].ToString(),
                            prd_barcode = row["Barcode"].ToString(),
                            prd_unit_price = row["UnitPrice"].ToString(),
                            prd_stock_qty = row["StockQty"].ToString(),
                            prd_IsActive = row["IsActive"].ToString(),
                            prd_unit_type = row["UnitType"].ToString()

                        };

                        clientList.Add(client);
                    }

                    result.StatusCode = 200;
                    result.ResultSet = clientList;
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
        public Response GetProductById(ProductRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "2";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<ProductModel> clientList = new List<ProductModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        ProductModel client = new ProductModel
                        {

                            prd_product_id = row["ProductId"].ToString(),
                            prd_product_name = row["ProductName"].ToString(),
                            prd_barcode = row["Barcode"].ToString(),
                            prd_unit_price = row["UnitPrice"].ToString(),
                            prd_stock_qty = row["StockQty"].ToString(),
                            prd_IsActive = row["IsActive"].ToString(),
                            prd_unit_type = row["UnitType"].ToString(),
                            IMAGEURL = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority)
                               + "/Product/PhotoPrivew?prd_product_id="
                               + row["ProductId"].ToString()

                        };

                        clientList.Add(client);
                    }

                    result.StatusCode = 200;
                    result.ResultSet = clientList;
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