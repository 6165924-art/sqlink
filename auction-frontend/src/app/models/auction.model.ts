export interface Auction {
  id: number;
  title: string;          // כותרת המכירה [cite: 26]
  currentPrice: number;   // המחיר הגבוה ביותר [cite: 27]
  status: 'Open' | 'Closed'; // סטטוס המכירה [cite: 28]
  endTime: Date;          // לחישוב זמן שנותר [cite: 29]
}

export interface BidRequest {
  auctionId: number;
  amount: number;
}