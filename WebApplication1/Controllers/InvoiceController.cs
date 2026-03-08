using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Interfaces;
using WebApplication1.Models.RequestApiModels;

namespace WebApplication1.Controllers
{
    public class InvoiceController : Controller
    {

        private readonly IInvoice _Invoice;

        public InvoiceController(IInvoice InvoiceService)
        {
            _Invoice = InvoiceService;
        }

        [HttpPost]
        public ActionResult InvoiceHeader(InoiveRequestAPI requestAPI)
        {
            //  var userId = HttpContext.Items["UserId"]?.ToString();
            //   requestAPI.P_UID = userId;
            return Json(_Invoice.InvoiceHeader(requestAPI), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AddproductToInvoice(InoiveRequestAPI requestAPI)
        {
            //  var userId = HttpContext.Items["UserId"]?.ToString();
            //   requestAPI.P_UID = userId;
            return Json(_Invoice.AddproductToInvoice(requestAPI), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult PrintInvoice(InoiveRequestAPI requestAPI)
        {
            //  var userId = HttpContext.Items["UserId"]?.ToString();
            //   requestAPI.P_UID = userId;
            return Json(_Invoice.PrintInvoice(requestAPI), JsonRequestBehavior.AllowGet);
        }

        // GET: Invoice
        public ActionResult Index()
        {
            return View();
        }
    }
}