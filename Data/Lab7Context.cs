using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Lab7.Models;

namespace Lab7.Data
{
    public class Lab7Context : DbContext
    {
        public Lab7Context (DbContextOptions<Lab7Context> options)
            : base(options)
        {
        }

        public DbSet<Lab7.Models.book> book { get; set; } = default!;
        public DbSet<Lab7.Models.usersaccounts> usersaccounts { get; set; }
        public DbSet<Lab7.Models.bookorder> bookorder { get; set; }
        public DbSet<Lab7.Models.orderline> orderline { get; set; }
        public DbSet<Lab7.Models.items> items { get; set; }
    }
}
