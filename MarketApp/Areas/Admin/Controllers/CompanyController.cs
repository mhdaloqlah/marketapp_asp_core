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
    public class CompanyController : Controller
    {

        private readonly IUnitOfwork _unitOfwork;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public CompanyController(IUnitOfwork unitOfwork, IWebHostEnvironment webHostEnvironment)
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
            Company company = new();
            if (id==null || id==0)
            {
                //Create Product
                return View(company);
            }
            else
            {
                
                company = _unitOfwork.Company.GetFirstOrDefault(x => x.Id == id);
                return View(company);

            }

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(Company obj)
        {
            
            if (ModelState.IsValid)
            {
               

                if (obj.Id == 0)
                {
                    _unitOfwork.Company.Add(obj);
                    TempData["success"] = "Company Created Suceccfully";

                }
                else
                {
                    _unitOfwork.Company.Update(obj);
                    TempData["success"] = "Company Updated Suceccfully";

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
            var companyList = _unitOfwork.Company.GetAll();
            return Json(new { data = companyList });
        }

        [HttpDelete]
        public IActionResult Delete(int? id)
        {
            var obj = _unitOfwork.Company.GetFirstOrDefault(x => x.Id == id);
            if (obj == null)
            {
                return Json(new {success=false,message="Error while deleting"});
            }

           

            _unitOfwork.Company.Remove(obj);
            _unitOfwork.Save();
            return Json(new { success = true, message = "Company deleted successfully" });


        }
        #endregion
    }


}
