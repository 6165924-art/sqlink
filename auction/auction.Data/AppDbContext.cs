using Microsoft.EntityFrameworkCore;  
using auction.Core;                   
using auction.Core.Entities;  


namespace auction.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Auction> Auctions { get; set; }
        public DbSet<Bid> Bids { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
    }
}