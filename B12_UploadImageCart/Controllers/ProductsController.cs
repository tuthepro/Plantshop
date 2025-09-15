using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using B12_UploadImageCart.Migrations;
using B12_UploadImageCart.Models;

namespace B12_UploadImageCart.Controllers
{
    public class ProductsController : Controller
    {
        dbcontext db = new dbcontext();
        // GET: Products
        public ActionResult Index(string category = null, int page = 1)
        {
            List<Product> pros = db.Products.ToList();
            if (!string.IsNullOrEmpty(category))
            {
                pros = db.Products.Where(p => p.Category == category).ToList();
            }
            ViewBag.Category = category;
            

            
            //Paging
            int pageSize = 4;
            int TongPage = (int)(Math.Ceiling((pros.Count) / (double)(pageSize)));
            ViewBag.Page = page;
            ViewBag.TongPage = TongPage;
            pros = pros.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return View(pros);
        }
        public ActionResult Details(int id)
        {
            List<Product> pros = db.Products.ToList();
            foreach (var item in pros)
            {
                if (item.ProId == id)
                {
                    return View(item);
                }
            }
            return View();
        }
    }
}