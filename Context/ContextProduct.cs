using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebNetCore.Models;

namespace WebNetCore
{
    public class ContextProduct : DbContext
    {
        public ContextProduct(DbContextOptions<ContextProduct> options) : base(options)
        {

        }
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
