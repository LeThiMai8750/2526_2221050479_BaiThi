

using _2526_2221050479_BaiThi;
using Microsoft.EntityFrameworkCore;

namespace _2526_2221050479_BaiThi.Data
{
        public  class LeThiMaiDb : DbContext 
    { 
        public  LeThiMaiDb(DbContextOptions<LeThiMaiDb> options): base(options)

        {
               
        }
        public DbSet<NhaCungCap> NhaCungCaps { get; set; }
    }
}


