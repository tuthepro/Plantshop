using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using B12_UploadImageCart.Models;

namespace B12_UploadImageCart.Controllers
{
    public class SearchController : Controller
    {
        // GET: Search
        public ActionResult Index(string search="")
        {
            dbcontext db = new dbcontext();
            var result = db.Products.Where(p => p.Name.Contains(search)).ToList();
            ViewBag.Search = search;
            return View(result);
        }
    }
}