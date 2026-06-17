import { Component, OnInit } from '@angular/core';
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

  private roomsSubject = new BehaviorSubject<any[]>([]);
  rooms$: Observable<any[]> = this.roomsSubject.asObservable();



  // Add these properties to your Lobby Component class
  developerLogs: string[] = [];



  constructor(
    private signalRService: SignalRService,
    private router: Router,
    private accountService: AccountService
  ) {}


    
  async ngOnInit() {
    try {
      console.log('[Lobby Setup] Verifying connection state...');
      
      // 1. If the guard started it but it's still connecting, wait for it!
      if (!this.signalRService.isConnected()) {
        console.log('[Lobby Setup] Connection is not fully up yet. Awaiting initialization...');
        await this.signalRService.startConnection(); 
      }

      // 2. Now that we are guaranteed to be connected, proceed safely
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
      // 1. Gracefully shut down the active SignalR socket
      await this.signalRService.endConnection();

      // 2. Clear volatile memory tracking state
      this.accountService.setAuthenticated(false);

      // 3. Purge the token from browser storage so the Guard blocks future access
      localStorage.removeItem('catchat_jwt_token');
      console.log('[Lobby Action] Local credentials and session keys purged.');

      // 4. Redirect them straight back to the login window
      this.router.navigate(['/login']);
    } catch (err) {
      console.error('[Lobby Action] Fatal error encountered during sign-out:', err);
    }
  }
}