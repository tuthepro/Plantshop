using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;
using B12_UploadImageCart.Identity;
using B12_UploadImageCart.ViewModel;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace B12_UploadImageCart.Areas.Admin.Controllers
{
    public class UsersController : Controller
    {
        private readonly AppDbContext db;
        private readonly UserManager<AppUser> _userManager;

        // Constructor
        public UsersController()
        {
            db = new AppDbContext();
            var userStore = new UserStore<AppUser>(db);
            _userManager = new UserManager<AppUser>(userStore);
        }

        // GET: Admin/Users
        public ActionResult Index()
        {
            var users = db.Users.ToList();
            return View(users);
        }

        // GET: Admin/Users/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Register model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Dữ liệu không hợp lệ.";
                return View(model);
            }

            var user = new AppUser
            {
                UserName = model.Name,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Address = model.Address,
                City = model.City,
                Birthday = model.Birthday
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                TempData["Success"] = "Người dùng đã được thêm thành công!";
                return RedirectToAction("Index");
            }
            TempData["Error"] = "Thêm người dùng thất bại.";
            return View(model);
        }

        // GET: Admin/Users/Edit/5
        public async Task<ActionResult> Edit(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            var model = new Register
            {
                Id = user.Id,
                Name = user.UserName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                City = user.City,
                Birthday = user.Birthday
            };

            return View(model);
        }

        // POST: Admin/Users/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Register model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Dữ liệu không hợp lệ.";
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                return HttpNotFound();
            }

            user.UserName = model.Name;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.Address = model.Address;
            user.City = model.City;
            user.Birthday = model.Birthday;

            // Cập nhật mật khẩu nếu cung cấp
            if (!string.IsNullOrEmpty(model.Password))
            {
                var removePasswordResult = await _userManager.RemovePasswordAsync(user.Id);
                if (removePasswordResult.Succeeded)
                {
                    var addPasswordResult = await _userManager.AddPasswordAsync(user.Id, model.Password);
                    if (!addPasswordResult.Succeeded)
                    {
                        foreach (var error in addPasswordResult.Errors)
                        {
                            ModelState.AddModelError("", error);
                        }
                        TempData["Error"] = "Cập nhật mật khẩu thất bại.";
                        return View(model);
                    }
                }
            }

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["Success"] = "Thông tin người dùng đã được cập nhật thành công!";
                return RedirectToAction("Index");
            }

            // Nếu cập nhật không thành công, thêm lỗi vào ModelState
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }

            TempData["Error"] = "Cập nhật thông tin người dùng thất bại.";
            return View(model);
        }

        // GET: Admin/Users/Delete/5
        public async Task<ActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            var model = new Register
            {
                Id = user.Id,
                Name = user.UserName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                City = user.City,
                Birthday = user.Birthday
            };

            return View(model);
        }

        // POST: Admin/Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
            {
                TempData["Success"] = "Người dùng đã được xóa thành công!";
                return RedirectToAction("Index");
            }

            TempData["Error"] = "Xóa người dùng thất bại.";
            return RedirectToAction("Index");
        }
    }
}

