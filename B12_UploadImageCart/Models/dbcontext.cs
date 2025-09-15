using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace B12_UploadImageCart.Models
{
    public class dbcontext : DbContext
    {
        public dbcontext() : base("CS") { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Cart> Carts { get; set; }  
    }
}