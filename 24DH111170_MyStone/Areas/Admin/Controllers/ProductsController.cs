using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using _24DH111170_MyStone.Models;

namespace _24DH111170_MyStone.Areas.Admin.Controllers
{
    public class ProductsController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();

        // GET: Admin/Products
        public ActionResult Index(string search, int? categoryId, string sortOrder, int page = 1, int pageSize = 5)
        {
            // 1️⃣ Lấy danh sách sản phẩm kèm danh mục
            var query = db.Products.Include(p => p.Category).AsQueryable();

            // 2️⃣ Tìm kiếm theo tên hoặc mô tả
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    p.ProductName.Contains(search) ||
                    p.ProductDescription.Contains(search));
            }

            // 3️⃣ Lọc theo danh mục
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryID == categoryId.Value);
            }

            // 4️⃣ Sắp xếp
            switch (sortOrder)
            {
                case "name_desc":
                    query = query.OrderByDescending(p => p.ProductName);
                    break;
                case "price_asc":
                    query = query.OrderBy(p => p.ProductPrice);
                    break;
                case "price_desc":
                    query = query.OrderByDescending(p => p.ProductPrice);
                    break;
                default:
                    query = query.OrderBy(p => p.ProductName);
                    break;
            }

            // 5️⃣ Phân trang
            var total = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            // 6️⃣ Truyền dữ liệu sang View
            ViewBag.Categories = new SelectList(db.Categories, "CategoryID", "CategoryName");
            ViewBag.Search = search;
            ViewBag.SortOrder = sortOrder;
            ViewBag.CategoryId = categoryId;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalItems = total;

            return View(items);
        }

        // GET: Admin/Products/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var product = db.Products.Find(id);
            if (product == null) return HttpNotFound();
            return View(product);
        }

        // GET: Admin/Products/Create
        public ActionResult Create()
        {
            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName");
            return View();
        }
        // POST: Admin/Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product product, HttpPostedFileBase imageFile)
        {
            // ===== 1. Kiểm tra file ảnh (nếu có upload) =====
            if (imageFile != null && imageFile.ContentLength > 0)
            {
                string[] allowedExt = { ".jpg", ".jpeg", ".png", ".gif" };
                string ext = Path.GetExtension(imageFile.FileName)?.ToLower();

                if (!allowedExt.Contains(ext))
                {
                    ModelState.AddModelError("ProductImage", "Chỉ cho phép định dạng ảnh: JPG, PNG, GIF.");
                }
                else if (imageFile.ContentLength > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("ProductImage", "Kích thước ảnh tối đa là 2MB.");
                }
                else
                {
                    string imageDir = Server.MapPath("~/Content/images");
                    if (!Directory.Exists(imageDir))
                        Directory.CreateDirectory(imageDir);

                    string fileName = Guid.NewGuid().ToString("N") + ext;
                    string filePath = Path.Combine(imageDir, fileName);

                    imageFile.SaveAs(filePath);
                    product.ProductImage = fileName;
                }
            }

            // ===== 2. Kiểm tra tính hợp lệ của Model =====
            if (!ModelState.IsValid)
            {
                ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", product.CategoryID);
                return View(product);
            }

            // ===== 3. Thêm sản phẩm vào database =====
            db.Products.Add(product);
            db.SaveChanges();

            // ===== 4. Chuyển hướng sau khi thêm thành công =====
            TempData["Message"] = "Thêm sản phẩm mới thành công!";
            return RedirectToAction("Index");
        }







        // GET: Admin/Products/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

      
            var product = db.Products
                            .Include("Category")
                            .FirstOrDefault(p => p.ProductID == id);

            if (product == null)
                return HttpNotFound();

            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", product.CategoryID);
            return View(product);
        }

        // POST: Admin/Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ProductID,CategoryID,ProductName,ProductPrice,ProductDescription")] Product model, HttpPostedFileBase imageFile)
        {
            var productInDb = db.Products.Find(model.ProductID);
            if (productInDb == null) return HttpNotFound();

            // ✅ Xử lý upload ảnh
            if (imageFile != null && imageFile.ContentLength > 0)
            {
                var allowed = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var ext = Path.GetExtension(imageFile.FileName)?.ToLowerInvariant();
                if (!allowed.Contains(ext))
                {
                    ModelState.AddModelError("ProductImage", "Chỉ cho phép ảnh: .jpg, .png, .gif");
                }
                else if (imageFile.ContentLength > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("ProductImage", "Kích thước tối đa 2MB.");
                }
                else
                {
                    var imagesPath = Server.MapPath("~/Content/images");
                    if (!Directory.Exists(imagesPath)) Directory.CreateDirectory(imagesPath);
                    var fileName = Guid.NewGuid().ToString("N") + ext;
                    var path = Path.Combine(imagesPath, fileName);
                    imageFile.SaveAs(path);

                    // Xóa ảnh cũ
                    if (!string.IsNullOrEmpty(productInDb.ProductImage))
                    {
                        var old = Path.Combine(imagesPath, productInDb.ProductImage);
                        if (System.IO.File.Exists(old)) System.IO.File.Delete(old);
                    }

                    productInDb.ProductImage = fileName;
                }
            }

           
            if (ModelState.IsValid)
            {
                productInDb.ProductName = model.ProductName;
                productInDb.ProductPrice = model.ProductPrice;
                productInDb.ProductDescription = model.ProductDescription;

                // ⚙️ Giữ nguyên danh mục nếu không chọn mới
                if (model.CategoryID != 0 && model.CategoryID != null)
                {
                    productInDb.CategoryID = model.CategoryID;
                }

                db.Entry(productInDb).State = EntityState.Modified;
                db.SaveChanges();

                TempData["Message"] = "Cập nhật sản phẩm thành công!";
                return RedirectToAction("Index");
            }

            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", model.CategoryID);
            return View(model);
        }




        // GET: Admin/Products/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var product = db.Products.Find(id);
            if (product == null) return HttpNotFound();
            return View(product);
        }

        // POST: Admin/Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var product = db.Products.Find(id);
            if (product == null) return HttpNotFound();

            // delete image file
            if (!string.IsNullOrEmpty(product.ProductImage))
            {
                var imagesPath = Server.MapPath("~/Content/images");
                var file = Path.Combine(imagesPath, product.ProductImage);
                if (System.IO.File.Exists(file)) System.IO.File.Delete(file);
            }

            db.Products.Remove(product);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

      




        // GET: Admin/Products/InitializeData
        public ActionResult InitializeData()
        {
            try
            {
                // Kiểm tra dữ liệu đã tồn tại
                if (db.Products.Any())
                {
                    TempData["Message"] = "Dữ liệu sản phẩm đã tồn tại, không thể khởi tạo lại.";
                    return RedirectToAction("Index");
                }

                // Tạo danh mục nếu chưa có
                var categories = new[]
                {
                    new Category { CategoryName = "Điện thoại" },
                    new Category { CategoryName = "Laptop" },
                    new Category { CategoryName = "Máy tính bảng" },
                    new Category { CategoryName = "Phụ kiện" }
                };

                foreach (var cat in categories)
                {
                    if (!db.Categories.Any(c => c.CategoryName == cat.CategoryName))
                    {
                        db.Categories.Add(cat);
                    }
                }
                db.SaveChanges();

                // Lấy ID các danh mục
                var phoneId = db.Categories.First(c => c.CategoryName == "Điện thoại").CategoryID;
                var laptopId = db.Categories.First(c => c.CategoryName == "Laptop").CategoryID;
                var tabletId = db.Categories.First(c => c.CategoryName == "Máy tính bảng").CategoryID;
                var accessoryId = db.Categories.First(c => c.CategoryName == "Phụ kiện").CategoryID;

                // Tạo sản phẩm mẫu
                var products = new[]
                {
                    new Product 
                    {
                        CategoryID = phoneId,
                        ProductName = "iPhone 15 Pro Max",
                        ProductPrice = 34990000M,
                        ProductDescription = "iPhone 15 Pro Max - Camera 48MP, chip A17 Pro, khung titan",
                        ProductImage = "iphone15.jpg"
                    },
                    new Product 
                    {
                        CategoryID = phoneId,
                        ProductName = "Samsung Galaxy S23 Ultra",
                        ProductPrice = 31990000M,
                        ProductDescription = "S23 Ultra - Camera 200MP, S Pen, Snapdragon 8 Gen 2",
                        ProductImage = "s23ultra.jpg"
                    },
                    new Product 
                    {
                        CategoryID = laptopId,
                        ProductName = "MacBook Pro M2",
                        ProductPrice = 45990000M,
                        ProductDescription = "MacBook Pro 14 inch - Chip M2 Pro, 16GB RAM, 512GB SSD",
                        ProductImage = "macbook.jpg"
                    },
                    new Product 
                    {
                        CategoryID = laptopId,
                        ProductName = "Dell XPS 13 Plus",
                        ProductPrice = 41990000M,
                        ProductDescription = "Dell XPS 13 Plus - Core i7 Gen 12, 16GB RAM, 512GB SSD",
                        ProductImage = "xps13.jpg"
                    },
                    new Product 
                    {
                        CategoryID = tabletId,
                        ProductName = "iPad Pro M2",
                        ProductPrice = 28990000M,
                        ProductDescription = "iPad Pro M2 12.9 inch - Màn hình mini-LED, Apple Pencil 2",
                        ProductImage = "ipadpro.jpg"
                    },
                    new Product 
                    {
                        CategoryID = accessoryId,
                        ProductName = "Apple Watch Series 9",
                        ProductPrice = 12990000M,
                        ProductDescription = "Apple Watch S9 - Chip S9, màn hình OLED luôn bật",
                        ProductImage = "watch9.jpg"
                    },
                    new Product 
                    {
                        CategoryID = accessoryId,
                        ProductName = "AirPods Pro 2",
                        ProductPrice = 6990000M,
                        ProductDescription = "AirPods Pro 2 - Chống ồn chủ động, chip H2",
                        ProductImage = "airpods.jpg"
                    }
                };

                // Thêm vào database
                db.Products.AddRange(products);
                db.SaveChanges();

                TempData["Message"] = "Đã khởi tạo dữ liệu mẫu thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi khởi tạo dữ liệu: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}