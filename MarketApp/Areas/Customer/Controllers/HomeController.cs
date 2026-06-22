using System.Diagnostics;
using System.Security.Claims;
using MarketDataAccess.Repository.IRepository;
using MarketModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketApp.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUnitOfwork _unitOfwork;
        public HomeController(ILogger<HomeController> logger, IUnitOfwork unitOfwork)
        {
            _logger = logger;
            _unitOfwork = unitOfwork;
        }

        public IActionResult Index()
        {
            IEnumerable<Product> products = _unitOfwork.Product.GetAll(includeProperties:"Category,CoverType");
            return View(products);
        }

        public IActionResult Details(int productid)
        {
            ShoppingCart cartObj = new();
             cartObj.ProductId = productid;
            cartObj.Product=  _unitOfwork.Product.GetFirstOrDefault(x=>x.Id== productid, includeProperties:"Category,CoverType");
            cartObj.Count = 1;
            return View(cartObj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult Details(ShoppingCart shoppingCart)
        {
            var claimIdentity =(ClaimsIdentity) User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            ShoppingCart cartFromDb = _unitOfwork.ShoppingCart.GetFirstOrDefault(
                x=>x.ProductId==shoppingCart.ProductId &&
                x.ApplicationUserId==claim.Value
                );

            if (cartFromDb==null)
            {
                shoppingCart.ApplicationUserId = claim.Value;
                _unitOfwork.ShoppingCart.Add(shoppingCart);
            }
            else
            {
                _unitOfwork.ShoppingCart.IncreamentCount(cartFromDb, shoppingCart.Count);
            }

            
            _unitOfwork.Save();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}