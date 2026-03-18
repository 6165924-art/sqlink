import * as signalR from '@microsoft/signalr';
import { Injectable } from '@angular/core';
import { Subject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class SignalRService {
  private hubConnection: signalR.HubConnection;
  
  // Subject לעדכון רכיבים על מחיר חדש
  public priceUpdated$ = new Subject<{auctionId: number, newPrice: number}>();
  
  // ✅ Subject חדש לעדכון שהמכירה נסגרה
  public auctionClosed$ = new Subject<number>();

  constructor() {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl('https://localhost:7201/api/auctions')
      .withAutomaticReconnect()
      .build();

    this.startConnection();
    
    // האזנה לעדכוני מחיר
    this.hubConnection.on('ReceiveNewBid', (auctionId, newPrice) => {
      this.priceUpdated$.next({ auctionId, newPrice });
    });

    // ✅ כאן מכניסים את ההאזנה לסגירת מכירה
    this.hubConnection.on('AuctionClosed', (auctionId: number) => {
      // עדכון ה-UI שהמכירה נסגרה ואין להגיש הצעות יותר
      this.auctionClosed$.next(auctionId);
    });
  }

  private startConnection() {
    this.hubConnection.start().catch(err => console.error('SignalR Error: ', err));
  }
}