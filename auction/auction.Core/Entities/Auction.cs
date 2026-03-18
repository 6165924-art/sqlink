using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace auction.Core.Entities
{
    public class Auction
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal CurrentPrice { get; set; }
        public DateTime EndTime { get; set; }
        public AuctionStatus Status { get; set; }
    }

    public enum AuctionStatus
    {
        Active,
        Closed
    }
}
