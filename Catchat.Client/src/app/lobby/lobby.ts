import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BehaviorSubject, Observable } from 'rxjs'; // 1. Import RxJS types
import { SignalRService } from '../services/signalrservice';

@Component({
  selector: 'app-lobby',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './lobby.html',
  styleUrl: './lobby.css',
})
export class Lobby implements OnInit {
  // 2. Define a Subject to hold our data stream
  private roomsSubject = new BehaviorSubject<any[]>([]);
  
  // 3. Expose as an Observable for the template to consume
  rooms$: Observable<any[]> = this.roomsSubject.asObservable();

  constructor(private signalRService: SignalRService) {}

  async ngOnInit() {
    try {
        if (this.signalRService.hubConnection) {
            const data = await this.signalRService.hubConnection.invoke('GetAvailableRooms');
            
            // 4. "Push" the new data into the stream
            // The async pipe in the template will now automatically detect this change
            this.roomsSubject.next(data);
        }
    } catch (err) {
        console.error("Fetch failed:", err);
    }
  }
}