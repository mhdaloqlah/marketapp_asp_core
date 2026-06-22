using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using MarketDataAccess.Data;
using MarketDataAccess.Repository.IRepository;
using MarketModels;
using Microsoft.EntityFrameworkCore;

namespace MarketDataAccess.Repository
{
    public class OrderDetailRepository :Repository<OrderDetail>, IOrderDetailRepository
    {
        private ApplicationDbContext _db;
        public OrderDetailRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

       

        public void Update(OrderDetail obj)
        {
            _db.Update(obj);
        }
    }
}
