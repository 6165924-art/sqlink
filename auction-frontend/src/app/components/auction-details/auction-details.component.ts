import { Component, inject, OnInit, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { SignalRService } from '../../services/signalr.service';
import { Auction } from '../../models/auction.model';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-auction-details',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './auction-details.component.html',
  styleUrl: './auction-details.component.scss'
})
export class AuctionDetailsComponent implements OnInit {
  private http = inject(HttpClient);
  private signalR = inject(SignalRService);

  // שימוש ב-Signal לניהול מצב המכירה
  auction = signal<Auction | null>(null);
  bidAmount = signal<number>(0);

  ngOnInit() {
    // טעינת הנתונים (נניח מ-ID ב-URL)
    this.http.get<Auction>('api/auctions/1').subscribe(data => {
      this.auction.set(data);
      this.bidAmount.set(data.currentPrice + 1);
    });

    // האזנה לעדכונים בזמן אמת מה-SignalR [cite: 21, 45]
    this.signalR.priceUpdated$.subscribe(update => {
      if (this.auction()?.id === update.auctionId) {
        this.auction.update(current =>
          current ? { ...current, currentPrice: update.newPrice } : null
        );
      }
    });

    this.signalR.auctionClosed$.subscribe(closedId => {
      if (this.auction()?.id === closedId) {
        // עדכון ה-Signal לסטטוס סגור [cite: 28, 54]
        this.auction.update(current =>
          current ? { ...current, status: 'Closed' } : null
        );
      }
    });
  }

  placeBid() {
    const currentAuction = this.auction();
    if (!currentAuction) return;

    // וולידציה למניעת הצעות לא תקינות [cite: 38, 43]
    if (this.bidAmount() <= currentAuction.currentPrice) {
      alert('ההצעה חייבת להיות גבוהה מהמחיר הנוכחי');
      return;
    }

    this.http.post('api/bids', {
      auctionId: currentAuction.id,
      amount: this.bidAmount()
    }).subscribe({
      error: (err) => alert('שגיאה: ייתכן ומישהו אחר הקדים אותך') // טיפול ב-Concurrency [cite: 41, 79]
    });
  }
}
