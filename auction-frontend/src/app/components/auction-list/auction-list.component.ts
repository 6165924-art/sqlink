import { Component, OnInit, signal } from '@angular/core';
import { Auction } from '../../models/auction.model';
import { SignalRService } from '../../services/signalr.service';
import { HttpClient } from '@angular/common/http'; 

@Component({
  selector: 'app-auction-list',
  standalone: true,
  imports: [],
  templateUrl: './auction-list.component.html',
  styleUrl: './auction-list.component.scss'
})
export class AuctionListComponent implements OnInit {
  // auctions: Auction[] = [];

  constructor(private http: HttpClient, private signalR: SignalRService) {}
  auctions = signal<Auction[] | []>([]);

  ngOnInit() {
    // טעינה ראשונית
    this.http.get<Auction[]>('api/auctions').subscribe(data => this.auctions.set(data) );

    // עדכון המחיר ברשימה בזמן אמת [cite: 21, 49]
    this.signalR.priceUpdated$.subscribe(update => {
      const auction = this.auctions().find(a => a.id === update.auctionId);
      if (auction) auction.currentPrice = update.newPrice;
    });
  }
}