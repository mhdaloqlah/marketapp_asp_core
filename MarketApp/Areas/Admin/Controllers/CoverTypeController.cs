using MarketDataAccess.Data;
using MarketDataAccess.Repository.IRepository;
using MarketModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace MarketApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CoverTypeController : Controller
    {

        private readonly IUnitOfwork _unitOfwork;

        public CoverTypeController(IUnitOfwork unitOfwork)
        {
            _unitOfwork = unitOfwork;
        }

        public IActionResult Index()
        {
            IEnumerable<CoverType> obj = _unitOfwork.CoverType.GetAll();
            return View(obj);
        }

        //Get
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CoverType obj)
        {
            if (obj.Name == obj.Id.ToString())
            {
                ModelState.AddModelError("Name", "You cant use the same name and display order");
            }
            if (ModelState.IsValid)
            {
                _unitOfwork.CoverType.Add(obj);
                _unitOfwork.Save();
                TempData["success"] = "Cover Type Created Suceccfully";
                return RedirectToAction(nameof(Index));
            }
            return View(obj);
        }

        //Get
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var obj = _unitOfwork.CoverType.GetFirstOrDefault(x => x.Id == id);
            if (obj == null)
            {
                return NotFound();
            }
            return View(obj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CoverType obj)
        {
            if (obj.Name == obj.Id.ToString())
            {
                ModelState.AddModelError("Name", "You cant use the same name and Id order");
            }
            if (ModelState.IsValid)
            {
                _unitOfwork.CoverType.Update(obj);
                _unitOfwork.Save();
                TempData["success"] = "Cover Type Updated Suceccfully";

                return RedirectToAction(nameof(Index));
            }
            return View(obj);
        }
        //Delete
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var obj = _unitOfwork.CoverType.GetFirstOrDefault(x => x.Id == id);
            if (obj == null)
            {
                return NotFound();
            }
            return View(obj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePost(int? id)
        {
            var obj = _unitOfwork.CoverType.GetFirstOrDefault(x => x.Id == id);
            if (obj == null)
            {
                return NotFound();
            }

            _unitOfwork.CoverType.Remove(obj);
            _unitOfwork.Save();
            TempData["success"] = "Cover Type Deleted Suceccfully";

            return RedirectToAction(nameof(Index));

        }
    }
}
