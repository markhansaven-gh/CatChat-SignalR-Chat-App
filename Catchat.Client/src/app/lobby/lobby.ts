import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable } from 'rxjs';
import { SignalRService } from '../services/signalrservice';

@Component({
  selector: 'app-lobby',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './lobby.html',
  styleUrl: './lobby.css',
})
export class Lobby implements OnInit {

  private roomsSubject = new BehaviorSubject<any[]>([]);
  rooms$: Observable<any[]> = this.roomsSubject.asObservable();

  constructor(
    private signalRService: SignalRService,
    private router: Router
  ) {}

  async ngOnInit() {
    try {
      if (this.signalRService.hubConnection) {
        const data = await this.signalRService.hubConnection.invoke('GetAvailableRooms');
        this.roomsSubject.next(data);
      }
    } catch (err) {
      console.error('Failed to load rooms:', err);
    }
  }

  goToRoom(roomId: string) {
    this.router.navigate(['/inchat', roomId]);
  }
}