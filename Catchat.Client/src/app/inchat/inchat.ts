import { Component, OnInit, Signal, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { SignalRService } from '../services/signalrservice';
import { HttpClient } from '@angular/common/http'
import { InChatService } from '../services/inchat'
import { toSignal } from '@angular/core/rxjs-interop';
import { BehaviorSubject } from 'rxjs';
import { switchMap } from 'rxjs/operators';
import { effect } from '@angular/core';
import { FormsModule } from '@angular/forms'
import { AccountService } from '../services/account';
import { WritableSignal } from '@angular/core';

@Component({
  selector: 'app-inchat',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './inchat.html',
  styleUrl: './inchat.css',
})
export class Inchat implements OnInit {

  draftMessage: string                      = '';
  roomId: string | null                     = null;
  userAlias: WritableSignal<string>         = signal('');
  userProfilePicId: WritableSignal<string>  = signal('');

  private roomTrigger = new BehaviorSubject<string | null>(null);

  messages = toSignal(
    this.roomTrigger.pipe(
      switchMap(id => id ? this.inChatService.getAllMessages(id) : [])
    ), 
    { initialValue: [] }
  );

  catSlots: number[] = [];

  constructor(
    private signalRService: SignalRService,
    private router: Router,
    private route: ActivatedRoute,
    private inChatService: InChatService,
    private accountService: AccountService
  ) {

    effect(() => {
        console.log('Messages updated:', this.messages());
      });
      
  }

  async ngOnInit() {

    console.log('Trying to get curUserAlias here in chat ...');
    const curUserAlias : string | null = this.accountService.getUsersCatAlias();
    if (curUserAlias === null) { 
      console.error('curUserAlias is NULL!!');
    } else { 
      this.userAlias.set(curUserAlias);
    }

    const curUserProfilePicId : string | null = this.accountService.getUsersProfilePicId();
    console.log('curUserProfilePicId',curUserProfilePicId);
    

    this.roomId = this.route.snapshot.paramMap.get('id');



    if (!this.roomId) {
      console.error('No roomId found in route');
      return;
    }

    try {
      if (this.signalRService.hubConnection) {

        await this.signalRService.hubConnection.invoke(
          'JoinRoom',
          this.roomId
        );

        // TEMPORARY
        this.catSlots = Array(1).fill(0);

      }

    } catch (err) {
      console.error('JoinRoom failed:', err);
    }


    console.log('we are now in the room we need ' +
      'to readout the chat message data here?');

    this.roomTrigger.next(this.roomId);

    console.log(this.messages());

  }

  async sendMessage(newMessageStr : string) { 

    if (!this.draftMessage.trim()) return;

    if (!this.signalRService.hubConnection) {
      console.error('SignalR Hub connection is not established.');
      return;
    }

    // 2. Guard against empty strings
    if (!newMessageStr.trim()) return;

    try { 
      await this.signalRService.hubConnection.invoke(
        'SendMessageToRoom',
        this.roomId,
        this.draftMessage
      );

      this.roomTrigger.next(this.roomId);

      this.draftMessage = '';
    } catch (err) { 
      console.error(err);
    }
  }

  async leaveRoom() {
    try { 
      await this.signalRService.hubConnection.invoke(
        'LeaveRoom',
        this.roomId
      );

      this.router.navigate(['/lobby']);
    } catch (err) { 
      console.error(`Leave room error: ${err}`);
    }
  }
}