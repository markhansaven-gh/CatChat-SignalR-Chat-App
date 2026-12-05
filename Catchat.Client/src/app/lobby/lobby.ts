
import { Component } from '@angular/core';
import { OnInit } from '@angular/core'
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable } from 'rxjs';
import { SignalRService } from '../services/signalrservice';
import { AccountService } from '../services/account'

@Component({
  selector: 'app-lobby',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './lobby.html',
  styleUrl: './lobby.css',
})
export class Lobby implements OnInit {

  private roomsSubject: BehaviorSubject<any[]> = new BehaviorSubject<any[]>([]); 
  rooms$: Observable<any[]> = this.roomsSubject.asObservable();

  developerLogs: string[] = [];

  constructor(
    private signalRService: SignalRService,
    private router: Router,
    private accountService: AccountService
  ) {}
    
  async ngOnInit() {
    try {
      console.log('[Lobby Setup] Verifying connection state...');

      if (!this.signalRService.isConnected()) {
        console.log('[Lobby Setup] Connection is not fully up yet. Awaiting initialization...');
        await this.signalRService.startConnection(); 
      }

      if (this.signalRService.hubConnection) {

        const data = await this.signalRService.hubConnection.invoke('GetAvailableRooms');

        this.roomsSubject.next(data);
        this.developerLogs.push(`Success! Loaded ${data?.length || 0} rooms.`);
      } else {
        console.warn('[Lobby Warning] Hub connection missing despite initialization attempt.')
        this.router.navigate(['/login']);
      }
      
    } catch (err) {
      console.error('Failed to load rooms:', err);
      this.developerLogs.push(`HTTP CRASH: ${err || JSON.stringify(err)}`);
    }
  }

  goToRoom(roomId: string) {
    this.router.navigate(['/inchat', roomId]);
  }

  async onLogout() {
    console.log('[Lobby Action] Logout triggered. Initiating teardown cascade...');
    
    try {
      await this.signalRService.endConnection();
      this.accountService.setAuthenticated(false);
      localStorage.removeItem('catchat_jwt_token');
      console.log('[Lobby Action] Local credentials and session keys purged.');

      this.router.navigate(['/login']);
    } catch (err) {
      console.error('[Lobby Action] Fatal error encountered during sign-out:', err);
    }
  }
}