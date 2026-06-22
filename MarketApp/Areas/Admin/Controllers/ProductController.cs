using MarketDataAccess.Data;
using MarketDataAccess.Repository;
using MarketDataAccess.Repository.IRepository;
using MarketModels;
using MarketModels.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace MarketApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {

        private readonly IUnitOfwork _unitOfwork;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(IUnitOfwork unitOfwork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfwork = unitOfwork;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            return View();
        }

      
        //Get
        public IActionResult Upsert(int? id)
        {
            ProductVM product = new();
            product.Product = new();
            product.CategoryList = _unitOfwork.Category.GetAll()
                .Select(x => new SelectListItem()
            {
                Text = x.Name,
                Value = x.Id.ToString()
            });
            product.CoverTypeList = _unitOfwork.CoverType.GetAll().
                Select(x => new SelectListItem()
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }) ;
            if (id == null || id == 0)
            {
                //Create Product

                return View(product);
            }
            else
            {
                
                product.Product = _unitOfwork.Product.GetFirstOrDefault(x => x.Id == id);
                return View(product);

            }

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(ProductVM obj,IFormFile? file)
        {
            
            if (ModelState.IsValid)
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                if (file!=null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath,@"images\products");
                    var extenion = Path.GetExtension(file.FileName);
                    if (obj.Product.ImageUrl!=null)
                    {
                        var oldImagPath = Path.Combine(wwwRootPath, obj.Product.ImageUrl.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagPath))
                        {
                            System.IO.File.Delete(oldImagPath);
                        }
                    }
                    using (var fileStream = new  FileStream(Path.Combine(uploads,fileName+extenion),FileMode.Create))
                    {
                        file.CopyTo(fileStream);
                    }
                    obj.Product.ImageUrl = @"images\products\"+fileName+extenion;
                }

                if (obj.Product.Id == 0)
                {
                    _unitOfwork.Product.Add(obj.Product);
                    TempData["success"] = "Product Created Suceccfully";

                }
                else
                {
                    _unitOfwork.Product.Update(obj.Product);
                    TempData["success"] = "Product Updated Suceccfully";

                }



                _unitOfwork.Save();

                return RedirectToAction(nameof(Index));
            }
            return View(obj);
        }
       

        
        #region API CALLS

        [HttpGet]
        public IActionResult GetAll()
        {
            var productList = _unitOfwork.Product.GetAll(includeProperties:"Category,CoverType");
            return Json(new { data = productList });
        }

        [HttpDelete]
        public IActionResult Delete(int? id)
        {
            var obj = _unitOfwork.Product.GetFirstOrDefault(x => x.Id == id);
            if (obj == null)
            {
                return Json(new {success=false,message="Error while deleting"});
            }

            var oldImagPath = Path.Combine(_webHostEnvironment.WebRootPath, obj.ImageUrl.TrimStart('\\'));
            if (System.IO.File.Exists(oldImagPath))
            {
                System.IO.File.Delete(oldImagPath);
            }

            _unitOfwork.Product.Remove(obj);
            _unitOfwork.Save();
            return Json(new { success = true, message = "Product deleted successfully" });


        }
        #endregion
    }


}
