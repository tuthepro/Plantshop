using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using B12_UploadImageCart.Models;
using System.IO;
using B12_UploadImageCart.Migrations;
using System.Web.UI;

namespace B12_UploadImageCart.Areas.Admin.Controllers
{
    public class ProductController : Controller
    {
        private dbcontext db = new dbcontext(); // Sử dụng dbcontext trong suốt controller

        // GET: Admin/Product/Index
        public ActionResult Index(string category = null, int page = 1)
        {

            List<Product> pros = db.Products.ToList(); // Lấy tất cả sản phẩm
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

        // GET: Admin/Product/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/Product/Create
        [HttpPost]       
        public ActionResult Create(Product product, HttpPostedFileBase imageFile)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra và xử lý file ảnh
                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    // Kiểm tra kích thước file
                    if (imageFile.ContentLength > 2000000) // 2MB
                    {
                        ModelState.AddModelError("Image", "Kích thước file không được lớn hơn 2MB.");
                        return View();
                    }

                    // Kiểm tra định dạng file ảnh
                    var allowedExtensions = new[] { ".jpg", ".png" };
                    var fileExtension = Path.GetExtension(imageFile.FileName).ToLower();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        ModelState.AddModelError("Image", "Chỉ chấp nhận file ảnh PNG hoặc JPG");
                        return View();
                    }

                    // Lưu thông tin sản phẩm vào cơ sở dữ liệu
                    product.Image = ""; // Gán mặc định giá trị ảnh trống

                    db.Products.Add(product);
                    db.SaveChanges(); // Lưu sản phẩm trước khi xử lý ảnh

                    // Lấy ID sản phẩm mới thêm vào
                    var productId = product.ProId;

                    // Tạo tên file ảnh
                    var fileName = productId.ToString() + fileExtension;
                    var path = Path.Combine(Server.MapPath("~/Images"), fileName);

                    // Lưu file ảnh vào thư mục Images
                    imageFile.SaveAs(path);

                    // Cập nhật trường Image của sản phẩm với tên file ảnh
                    product.Image = fileName;

                    // Cập nhật lại cơ sở dữ liệu với tên ảnh mới
                    db.Entry(product).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                }
                else
                {
                    // Nếu không có ảnh, chỉ lưu sản phẩm mà không có ảnh
                    product.Image = ""; // Nếu không có ảnh
                    db.Products.Add(product);
                    db.SaveChanges();
                }

                return RedirectToAction("Index");
            }

            return View(product); // Trả về View nếu có lỗi trong form
        }

        // GET: Admin/Product/Edit/{id}
        public ActionResult Edit(int id=1)
        {
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // POST: Admin/Product/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product product, HttpPostedFileBase imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    // Kiểm tra kích thước file
                    if (imageFile.ContentLength > 2000000) // 2MB
                    {
                        ModelState.AddModelError("Image", "Kích thước file không được lớn hơn 2MB.");
                        return View(product);
                    }

                    // Kiểm tra định dạng file ảnh
                    var allowedExtensions = new[] { ".jpg", ".png" };
                    var fileExtension = Path.GetExtension(imageFile.FileName).ToLower();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        ModelState.AddModelError("Image", "Chỉ chấp nhận file ảnh PNG hoặc JPG");
                        return View(product);
                    }

                    // Cập nhật ảnh mới nếu có
                    var fileName = product.ProId.ToString() + fileExtension;
                    var path = Path.Combine(Server.MapPath("~/Images"), fileName);
                    imageFile.SaveAs(path);
                    product.Image = fileName;
                }

                db.Entry(product).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(product);
        }

        // GET: Admin/Product/Delete/{id}
        public ActionResult Delete(int id=1)
        {
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // POST: Admin/Product/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Product product = db.Products.Find(id);
            if (product != null)
            {
                db.Products.Remove(product);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        
    }
}
