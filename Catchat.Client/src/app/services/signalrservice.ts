import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr'; // This should stop showing 'not found' after the npm install

@Injectable({ providedIn: 'root' })
export class SignalRService {
  // 1. Rename private field to _hubConnection
  private _hubConnection!: signalR.HubConnection;

  // 2. The getter now points to the private field
  public get hubConnection(): signalR.HubConnection {
    return this._hubConnection;
  }

  public async initConnection(token: string): Promise<void> {
    // 3. Assign to the private field
    this._hubConnection = new signalR.HubConnectionBuilder()
      .withUrl('http://localhost:5189/chathub', { 
        accessTokenFactory: () => token,
        transport: signalR.HttpTransportType.WebSockets 
      })
      .withAutomaticReconnect()
      .build();

    try {
      await this.hubConnection.start();
      console.log('SignalR Handshake Complete: Client is IN');
    } catch (err) {
      console.error('Handshake failed:', err);
    }

    // 1. Add this to initConnection in SignalRService
    this.hubConnection.onclose(err => {
      console.error('SignalR Connection LOST:', err);
    });

    // 2. Add this if you want to know when it reconnects automatically
    this.hubConnection.onreconnected(connectionId => {
      console.log('SignalR Reconnected! New ID:', connectionId);
    });


  }
}