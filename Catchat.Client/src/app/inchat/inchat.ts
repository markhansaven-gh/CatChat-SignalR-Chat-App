import { Component, OnInit, AfterViewInit, signal, WritableSignal, ViewChild, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { SignalRService } from '../services/signalrservice';
import { InChatService } from '../services/inchat';
import { FormsModule } from '@angular/forms';
import { AccountService } from '../services/account';

@Component({
  selector: 'app-inchat',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './inchat.html',
  styleUrl: './inchat.css',
})
export class Inchat implements OnInit {

  @ViewChild('chatContainer') 
  chatContainer!: ElementRef<HTMLDivElement>;

  draftMessageSignal: WritableSignal<string> = signal('');
  roomId: string | null                     = null;
  userAlias: WritableSignal<string>         = signal('');
  messages                                  = signal<any[]>([]);
  catSlots: number[]                        = [];

  constructor(
    private signalRService: SignalRService,
    private router: Router,
    private route: ActivatedRoute,
    private inChatService: InChatService,
    public accountService: AccountService
  ) {
    console.log('[Constructor] Component instance created.');
  }

  async ngOnInit() {

    const curUserAlias: string | null = this.accountService.getUsersCatAlias();
    if (curUserAlias === null) { 
      console.error('curUserAlias is NULL!!');
    } else { 
      this.userAlias.set(curUserAlias);
    }

    const curUserProfilePicId: string | null = this.accountService.getUsersProfilePicId();
    
    this.roomId = this.route.snapshot.paramMap.get('id');

    if (!this.roomId) {
      console.error('No roomId found in route');
      return;
    }

    this.inChatService.getAllMessages(this.roomId).subscribe({
      next: (history) => {
        console.log(`[HTTP History Fetch] Success. Loaded ${history?.length} past messages.`);
        this.messages.set(history);
        console.log('[HTTP History Fetch] Array pushed to signal. Directing layout scroll...');
        this.scrollToBottom(); 
      },
      error: (err) => console.error('[HTTP History Fetch] Failed to pull historical messages:', err)
    });






    // Replace your old SignalR try/catch block inside ngOnInit with this:
    try {
      console.log('[SignalR Setup] Verifying connection state...');
      
      // 1. If the guard started it but it's still connecting, wait for it!
      // We can poll or explicitly await the initialization path
      if (!this.signalRService.isConnected()) {
        console.log('[SignalR Setup] Connection is not fully up yet. Awaiting initialization...');
        await this.signalRService.startConnection(); 
      }

      // 2. Now that we are guaranteed to be connected, proceed safely
      if (this.signalRService.hubConnection) {
        console.log(`[SignalR Action] Invoking JoinRoom for ID: ${this.roomId}`);
        await this.signalRService.hubConnection.invoke('JoinRoom', this.roomId);
        this.catSlots = Array(1).fill(0);

        console.log('[SignalR Setup] Wiring up live ReceiveMessage event handler...');
        this.signalRService.hubConnection.on('ReceiveMessage', (incomingMessage: any) => {
          console.log('[WebSocket Push] New packet arrived over the socket:', incomingMessage);
          this.messages.update(currentMessages => [...currentMessages, incomingMessage]);
          console.log('[WebSocket Push] Signal array updated. Directing layout scroll...');
          this.scrollToBottom(); 
        });
      }
    } catch (err) {
      console.error('Room subscription pipeline execution failed:', err);
    }







 


  }


  async ngAfterViewInit() { 
    console.log(`**** chatContainer: ${this.chatContainer}`);
  }



  async sendMessage(newMessageStr: string) { 
    console.log(`[Action UI] Send triggered. Text buffer: "${this.draftMessageSignal()}"`);
    if (!this.signalRService.hubConnection) {
      console.error('SignalR Hub connection is not established.');
      return;
    }

    try { 
      await this.signalRService.hubConnection.invoke(
        'SendMessageToRoom',
        this.roomId,
        this.draftMessageSignal()
      );
      console.log('[SignalR Action] Invoke message sent cleanly.');
      this.draftMessageSignal.set('');
    } catch (err) { 
      console.error(err);
    }
  }

  async leaveRoom() {
    try { 
      await this.signalRService.hubConnection.invoke('LeaveRoom', this.roomId);
      this.router.navigate(['/lobby']);
    } catch (err) { 
      console.error(`Leave room error: ${err}`);
    }
  }


  private scrollToBottom(): void {
    console.log('[Scroll Routine] Container-level routine initialized.');
    
    try {
      setTimeout(() => {
        if (this.chatContainer) {
          const element = this.chatContainer.nativeElement;

          // Snap the inner scroll position to the absolute bottom of the div
          element.scrollTop = element.scrollHeight;
          
          console.log(`[Scroll Calculations] Container target top position set to: ${element.scrollHeight}`);
        } else {
          console.warn('[Scroll Routine] Attempted to scroll, but chatContainer was not bound.');
        }
      }, 50);
    } catch (err) {
      console.error('Container auto-scroll execution failed:', err);
    }
  }




}