using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using B12_UploadImageCart.Models;

namespace B12_UploadImageCart.Controllers
{
    public class HomeController : Controller
    {
        dbcontext db = new dbcontext();
        //
        // GET: /Home/
        public ActionResult Index()
        {
            dbcontext db = new dbcontext();
            List<Product> pros = db.Products.ToList();
            return View(pros);
        }
    }
}