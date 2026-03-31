using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using buoi7.Models;

namespace buoi7.Data
{
    public class buoi7Context : DbContext
    {
        public buoi7Context (DbContextOptions<buoi7Context> options)
            : base(options)
        {
        }

        public DbSet<buoi7.Models.Category> category { get; set; } = default!;
        public DbSet<buoi7.Models.Product> product { get; set; } = default!;
    }
}
