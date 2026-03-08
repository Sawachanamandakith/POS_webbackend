using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using WebApplication1.Models;
using WebApplication1.Models.RequestApiModels;

namespace WebApplication1.Interfaces
{
    public interface IProduct
    {
        Response AddProduct(ProductRequestAPI requestAPI);
        Response GetAllProduct(ProductRequestAPI requestAPI);
        Response GetProductById(ProductRequestAPI requestAPI);
        Response UpdateProduct(ProductRequestAPI requestAPI);
        Response UpdateProductStatus(ProductRequestAPI requestAPI);
        Response UpdateProductStock(ProductRequestAPI requestAPI);
        Response ReduceProductStock(ProductRequestAPI requestAPI);
        // add new method for image only
        Response UpdateProductImage(int productId, HttpPostedFileBase file);
    }
}
