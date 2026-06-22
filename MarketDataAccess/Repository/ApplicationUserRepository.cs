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
    public class ApplicationUserRepository :Repository<ApplicationUser>, IApplicationUserRepository
    {
        private ApplicationDbContext _db;
        public ApplicationUserRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

       

        public void Update(ApplicationUser obj)
        {
            _db.Update(obj);
        }
    }
}
