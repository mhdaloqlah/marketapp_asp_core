using System.Diagnostics;
using System.Security.Claims;
using MarektUtility;
using MarketDataAccess.Repository.IRepository;
using MarketModels;
using MarketModels.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace MarketApp.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize]
    public class CartController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUnitOfwork _unitOfwork;
        [BindProperty]
        public ShoppingCartVM ShoppingCartVM { get; set; }
        public int OrderTotal { get; set; }
        public CartController(ILogger<HomeController> logger, IUnitOfwork unitOfwork)
        {
            _logger = logger;
            _unitOfwork = unitOfwork;
        }

        public IActionResult Index()
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);

            ShoppingCartVM = new ShoppingCartVM()
            {
                ListCart = _unitOfwork.ShoppingCart.GetAll(x=>x.ApplicationUserId==claim.Value,includeProperties:"Product"),
                OrderHeader = new()
           
            };

            foreach (var cart in ShoppingCartVM.ListCart)
            {
                cart.Price = GetPriceBasedOnQuantity(cart.Count,
                    cart.Product.Price, 
                    cart.Product.Price50,
                    cart.Product.Price100);

                ShoppingCartVM.OrderHeader.OrderTotal += (cart.Price * cart.Count);
            }


            
            return  View(ShoppingCartVM);
        }


        public IActionResult Summary()
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);

            ShoppingCartVM = new ShoppingCartVM()
            {
                ListCart = _unitOfwork.ShoppingCart.GetAll(x => x.ApplicationUserId == claim.Value, includeProperties: "Product"),
                OrderHeader = new()
            };

            ShoppingCartVM.OrderHeader.ApplicationUser = _unitOfwork.ApplicationUser.GetFirstOrDefault(
                x=>x.Id == claim.Value
                );

            ShoppingCartVM.OrderHeader.Name = ShoppingCartVM.OrderHeader.ApplicationUser.Name;
            ShoppingCartVM.OrderHeader.StreetAddress = ShoppingCartVM.OrderHeader.ApplicationUser.StreetAddress;
            ShoppingCartVM.OrderHeader.PhoneNumber = ShoppingCartVM.OrderHeader.ApplicationUser.PhoneNumber;
            ShoppingCartVM.OrderHeader.City = ShoppingCartVM.OrderHeader.ApplicationUser.City;
            ShoppingCartVM.OrderHeader.State = ShoppingCartVM.OrderHeader.ApplicationUser.State;
            ShoppingCartVM.OrderHeader.PostalCode = ShoppingCartVM.OrderHeader.ApplicationUser.PostalCode;
            foreach (var cart in ShoppingCartVM.ListCart)
            {
                cart.Price = GetPriceBasedOnQuantity(cart.Count,
                    cart.Product.Price,
                    cart.Product.Price50,
                    cart.Product.Price100);

                ShoppingCartVM.OrderHeader.OrderTotal += (cart.Price * cart.Count);
            }



            return View(ShoppingCartVM);
        }


        [HttpPost]
        [ActionName("Summary")]
        [ValidateAntiForgeryToken]
        public IActionResult SummaryPost()
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            ShoppingCartVM.ListCart = _unitOfwork.ShoppingCart.GetAll(x => x.ApplicationUserId == claim.Value, includeProperties: "Product");

            ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusPending;
            ShoppingCartVM.OrderHeader.OrderStatus = SD.StatusPending;
            ShoppingCartVM.OrderHeader.OrderDate = DateTime.Now;
            ShoppingCartVM.OrderHeader.ApplicationUserId = claim.Value;

             
            foreach (var cart in ShoppingCartVM.ListCart)
            {
                cart.Price = GetPriceBasedOnQuantity(cart.Count,
                    cart.Product.Price,
                    cart.Product.Price50,
                    cart.Product.Price100);

                ShoppingCartVM.OrderHeader.OrderTotal += (cart.Price * cart.Count);
            }

            _unitOfwork.OrderHeader.Add(ShoppingCartVM.OrderHeader);
            _unitOfwork.Save();
            foreach (var cart in ShoppingCartVM.ListCart)
            {
                OrderDetail orderDetail = new()
                {
                    ProductId = cart.ProductId,
                    OrderId = ShoppingCartVM.OrderHeader.Id,
                    Price = cart.Price,
                    Count = cart.Count
                };
                _unitOfwork.OrderDetail.Add(orderDetail);
                _unitOfwork.Save();

            }
            _unitOfwork.ShoppingCart.RemoveRange(ShoppingCartVM.ListCart);
            _unitOfwork.Save();

            return RedirectToAction(nameof(Index),"Home");
        }

        public IActionResult minus(int cartId)
        {
            var cart = _unitOfwork.ShoppingCart.GetFirstOrDefault(
                x => x.Id == cartId
                );

            if (cart.Count <= 1)
            {
                _unitOfwork.ShoppingCart.Remove(cart);

            }
            else
            {
                _unitOfwork.ShoppingCart.DecreamentCount(cart, 1);

            }
            _unitOfwork.Save();
            return RedirectToAction(nameof(Index));
            return View();
        }

        public IActionResult remove(int cartId)
        {
            var cart = _unitOfwork.ShoppingCart.GetFirstOrDefault(
                x => x.Id == cartId
                );
            _unitOfwork.ShoppingCart.Remove(cart);
            _unitOfwork.Save();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult plus(int cartId)
        {
            var cart = _unitOfwork.ShoppingCart.GetFirstOrDefault(
                x => x.Id == cartId
                );
            _unitOfwork.ShoppingCart.IncreamentCount(cart, 1);
            _unitOfwork.Save();
            return RedirectToAction(nameof(Index));
        }
        private double GetPriceBasedOnQuantity(double quantity , double price,double price50, double price100)
        {
            if (quantity<=50)
            {
                return price;
            }
            else
            {
                if (quantity<=100)
                {
                    return price50;
                }
                else
                {
                    return price100; 
                }
            }
        }

        
    }
}