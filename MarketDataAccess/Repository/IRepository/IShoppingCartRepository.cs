using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MarketModels;

namespace MarketDataAccess.Repository.IRepository
{
    public interface IShoppingCartRepository:IRepository<ShoppingCart>
    {
        void Update(ShoppingCart obj);
        int IncreamentCount(ShoppingCart shoppingCart , int count);
        int DecreamentCount(ShoppingCart shoppingCart, int count);

    }
}
