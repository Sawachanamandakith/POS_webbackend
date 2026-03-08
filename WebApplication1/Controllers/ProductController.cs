using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.DataAccess;
using WebApplication1.Interfaces;
using WebApplication1.Models;
using WebApplication1.Models.RequestApiModels;

namespace WebApplication1.Controllers
{

    public class ProductController : Controller
    {
        private readonly IProduct _Product;

        public ProductController(IProduct productService)
        {
            _Product = productService;
        }

        //[HttpPost]
        //public ActionResult AddProduct(ProductRequestAPI requestAPI)
        //{
        //  //  var userId = HttpContext.Items["UserId"]?.ToString();
        // //   requestAPI.P_UID = userId;
        //    return Json(_Product.AddProduct(requestAPI), JsonRequestBehavior.AllowGet);
        //}
        [HttpPost]
        public ActionResult ProductAddWithImage(ProductRequestAPI requestAPI, HttpPostedFileBase file)
        {
            //var userId = HttpContext.Items["UserId"]?.ToString();
          //  requestAPI.P_UID = userId;

            var daProduct = new DAProduct();
            Response res = daProduct.AddProduct(requestAPI);

            if (res.StatusCode == 200)
            {
                int productCode = ((dynamic)res.ResultSet).ProductCode;

                // Save image if uploaded
                if (file != null && file.ContentLength > 0)
                {
                    string extension = Path.GetExtension(file.FileName);
                    //string folderPath = @"D:\DS_POS_System_Backend\DSMartWeb\Images";
                    //string folderPath = @"D:\sandaru\billing\MVC template C#\WebApplication1\Images";
                    string folderPath = @"C:\Users\LENOVO\OneDrive\Desktop\new_pos\image";
                    //string folderPath = @"D:\kusal\backend\PosSystem\BACKENDA\DS_POS\DS_POS_System_Backend\DSMartWeb\Images";

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string filePath = Path.Combine(folderPath, productCode + extension);
                    file.SaveAs(filePath);
                }
            }

            return Json(res, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult UpdateProduct(ProductRequestAPI requestAPI)
        {
          //  var userId = HttpContext.Items["UserId"]?.ToString();
         //   requestAPI.P_UID = userId;
            return Json(_Product.UpdateProduct(requestAPI), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateProductImage(int productId, HttpPostedFileBase file)
        {
            var daProduct = new DAProduct();
            var response = daProduct.UpdateProductImage(productId, file);
            return Json(response, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult UpdateProductStatus(ProductRequestAPI requestAPI)
        {
          //  var userId = HttpContext.Items["UserId"]?.ToString();
         //   requestAPI.P_UID = userId;
            return Json(_Product.UpdateProductStatus(requestAPI), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult UpdateProductStock(ProductRequestAPI requestAPI)
        {
          //  var userId = HttpContext.Items["UserId"]?.ToString();
         //   requestAPI.P_UID = userId;
            return Json(_Product.UpdateProductStock(requestAPI), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult ReduceProductStock(ProductRequestAPI requestAPI)
        {
          //  var userId = HttpContext.Items["UserId"]?.ToString();
         //   requestAPI.P_UID = userId;
            return Json(_Product.ReduceProductStock(requestAPI), JsonRequestBehavior.AllowGet);
        }

        //[HttpGet]
        //public ActionResult GetAllProduct(ProductRequestAPI requestAPI)
        //{
        //    //var userId = HttpContext.Items["UserId"]?.ToString();
        //    //requestAPI.P_UID = userId;
        //    return Json(_Product.GetAllProduct(requestAPI), JsonRequestBehavior.AllowGet);
        //}


        [HttpGet]
        public ActionResult GetAllProduct(ProductRequestAPI requestAPI)
        {
            var products = _Product.GetAllProduct(requestAPI);

            if (products.StatusCode == 200 && products.ResultSet is List<ProductModel> productList)
            {
                string baseUrl = $"{Request.Url.Scheme}://{Request.Url.Authority}";
                foreach (var product in productList)
                {
                    product.IMAGEURL = Url.Action("PhotoPrivew", "Product", new { product.prd_product_id }, Request.Url.Scheme);
                }
            }

            return Json(products, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetProductById(ProductRequestAPI requestAPI)
        {
            //var userId = HttpContext.Items["UserId"]?.ToString();
            //requestAPI.P_UID = userId;
            return Json(_Product.GetProductById(requestAPI), JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public ActionResult PhotoPrivew(string prd_product_id)
        {
            try
            {
                if (string.IsNullOrEmpty(prd_product_id))
                    return HttpNotFound("Invalid Product Code");

                //string folderPath = @"D:\DS_POS_System_Backend\DSMartWeb\Images";
                //string folderPath = @"D:\sandaru\billing\MVC template C#\WebApplication1\Images";
                string folderPath = @"C:\Users\LENOVO\OneDrive\Desktop\new_pos\image";
                //string folderPath = HostingEnvironment.MapPath("~/Images");


                // Find any file that matches the product code
                string[] files = Directory.GetFiles(folderPath, prd_product_id + ".*");
                if (files.Length == 0)
                    return HttpNotFound("Image not found");

                string filePath = files[0]; // take the first match

                string mimeType = "image/jpeg"; // default
                string ext = Path.GetExtension(filePath).ToLower();
                if (ext == ".png") mimeType = "image/png";
                else if (ext == ".gif") mimeType = "image/gif";

                var image = System.IO.File.OpenRead(filePath);
                return File(image, mimeType);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }




        // GET: Product
        public ActionResult Index()
        {
            return View();
        }
    }
}