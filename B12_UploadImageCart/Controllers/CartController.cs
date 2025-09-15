using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using B12_UploadImageCart.Models;

namespace B12_UploadImageCart.Controllers
{
    public class CartController : Controller
    {
        public ActionResult Index()
        {
            dbcontext db = new dbcontext();
            List<Cart> carts = db.Carts.ToList();
            return View(carts);
        }

        public ActionResult Add(int id = 0)
        {
            if (id > 0)
            {
                dbcontext db = new dbcontext();
                Cart cartItem = db.Carts.Where(cart => cart.ProId == id).FirstOrDefault();
                if (cartItem != null)
                {
                    cartItem.Quantity += 1;
                }
                else
                {
                    Cart cart = new Cart();
                    cart.ProId = id;
                    cart.Quantity = 1;
                    db.Carts.Add(cart);
                }
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public ActionResult UpdateQuantity(int quan = 0, int proid = 0)
        {
            dbcontext db = new dbcontext();
            if (quan > 0)
            {
                Cart cartItem = db.Carts.Where(cart => cart.ProId == proid).FirstOrDefault();
                if (cartItem != null)
                {
                    cartItem.Quantity = quan;
                    db.SaveChanges();
                }
            }

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id = 0)
        {
            dbcontext db = new dbcontext();
            if (id > 0)
            {
                Cart cartItem = db.Carts.Where(cart => cart.ProId == id).FirstOrDefault();
                if (cartItem != null)
                {
                    db.Carts.Remove(cartItem);
                    db.SaveChanges();
                }
            }

            return RedirectToAction("Index");
        }
        public ActionResult Checkout()
        {
            dbcontext db = new dbcontext();
            var carts = db.Carts.ToList();
            db.Carts.RemoveRange(carts);
            db.SaveChanges();

            TempData["Message"] = "Sản Phẩm Của Bạn Đã Được Thanh Toán <3";
            return RedirectToAction("Index");
        }
    }
}