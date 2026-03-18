import { Routes } from '@angular/router';
import { AuctionListComponent } from './components/auction-list/auction-list.component';
import { AuctionDetailsComponent } from './components/auction-details/auction-details.component';

export const routes: Routes = [
  { path: '', component: AuctionListComponent }, // דף הבית יציג את רשימת המכירות [cite: 24, 30]
  { path: 'auction/:id', component: AuctionDetailsComponent }, // דף פרטי מכירה [cite: 31, 32]
];