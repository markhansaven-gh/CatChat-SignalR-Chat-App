import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { API_CONFIG } from '../config/api.config';

@Injectable({ providedIn: 'root' })
export class SignalRService {
  
  private _hubConnection!: signalR.HubConnection;

  public get hubConnection(): signalR.HubConnection {
    return this._hubConnection;
  }

  /**
   * Checks the actual status of the SignalR state machine.
   * Returns true only if the connection is fully up and running.
   */
  public isConnected(): boolean {
    return this._hubConnection && this._hubConnection.state === signalR.HubConnectionState.Connected;
  }

  
  public async endConnection(): Promise<void> { 
    // 1. Guardrail: Make sure the connection object actually exists before touching it
    if (!this._hubConnection) {
      console.log('[SignalR Service] Aborted endConnection: No connection object exists.');
      return;
    }

    // 2. Guardrail: Only stop if we aren't already disconnected
    if (this._hubConnection.state === signalR.HubConnectionState.Disconnected) {
      console.log('[SignalR Service] Aborted endConnection: Socket is already Disconnected.');
      return;
    }

    try {
      console.log('[SignalR Service] Gracefully tearing down WebSocket pipeline...');
      
      // 3. Fire the native stop command and await the teardown handshake
      await this._hubConnection.stop();
      
      console.log('[SignalR Service] Connection terminated cleanly.');
    } catch (err) {
      console.error('[SignalR Service] Failed to stop connection gracefully:', err);
    }
  }   

  /**
   * Orchestrator method targeted by the Route Guard. Drops a guardrail against 
   * duplicate sockets and connects asynchronously using the current localStorage session.
   */
  public async startConnection(): Promise<void> {
    // If the socket is already actively connecting, connected, or reconnecting, back out.
    if (this._hubConnection && this._hubConnection.state !== signalR.HubConnectionState.Disconnected) {
      console.log(`[SignalR Service] Socket already active (State: ${this._hubConnection.state}). Aborting duplicate connection start.`);
      return;
    }

    const token = localStorage.getItem('catchat_jwt_token');
    if (!token) {
      console.warn('[SignalR Service] Aborted startConnection: No valid session token in storage.');
      return;
    }

    console.log('[SignalR Service] Bootstrapping background websocket handshake routine via token...');
    await this.initConnection(token);
  }

  public async initConnection(token: string): Promise<void> {
    this._hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(`${API_CONFIG.baseUrl}/chathub`, { 
        accessTokenFactory: () => token,
        transport: signalR.HttpTransportType.WebSockets 
      })
      .withAutomaticReconnect()
      .build();

    try {
      await this._hubConnection.start();
      console.log('SignalR Handshake Complete: Client is IN');
    } catch (err) {
      console.error('Handshake failed:', err);
    }

    this._hubConnection.onclose(err => {
      console.error('SignalR Connection LOST:', err);
    });

    this._hubConnection.onreconnected(connectionId => {
      console.log('SignalR Reconnected! New ID:', connectionId);
    });
  }
}