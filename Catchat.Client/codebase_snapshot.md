### File: src/main.ts
```typescript
import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { App } from './app/app';

bootstrapApplication(App, appConfig)
  .catch((err) => console.error(err));
```

### File: src/index.html
```typescript
<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <title>CatchatClient</title>
  <base href="/">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <link rel="icon" type="image/x-icon" href="favicon.ico">
</head>
<body>
  <app-root></app-root>
</body>
</html>
```

### File: src/models/ProfilePic.ts
```typescript
export class ProfilePic { 

    id: number = 0;
    gender: number = 0;
    index: number = 0;

    constructor(init?: Partial<ProfilePic>) { 
        Object.assign(this, init);
    }
}```

### File: src/models/Profile.ts
```typescript
export class Profile { 

    id: string = ''; // string because Guid
    loginalias: string = '';
    loginpassword: string = '';
    email: string = '';
    gender: number = 0;
    profilepicid: number = 0;
    favoritefoodid: number = 0;

    constructor(init?: Partial<Profile>) { 
        Object.assign(this, init);
    }
}```

### File: src/models/ChatRoomLobbyPic.ts
```typescript

export class ChatRoomLobbyPic { 

    id: number = 0;
    name: string = '';
    index: number = 0;

    constructor(init?: Partial<ChatRoomLobbyPic>) { 
        Object.assign(this, init);
    }
}```

### File: src/models/ChatRoom.ts
```typescript
export class ChatRoom { 
    id: string = '';                // Guid so string
    name: string = '';
    chatroomlobbypicid: number = 0;
    maxcatsallowed : number = 0;

    constructor(init?: Partial<ChatRoom>) { 
        Object.assign(this, init);
    }
}```

### File: src/models/ChatMessage.ts
```typescript
export class ChatMessage { 
    id: string = '';            // Guid so string
    chatRoomId: string = '';    // Guid so string
    profileId: string = '';     // Guid so string
    datetimeSent: Date = new Date();
    message: string = '';

    constructor(init?: Partial<ChatMessage>) { 
        Object.assign(this, init);
    }
}```

### File: src/models/FavoriteFoodPic.ts
```typescript
export class FavoriteFoodPic { 
    id: number      = 0;
    index: number   = 0;

    constructor(init?: Partial<FavoriteFoodPic>) { 
        Object.assign(this, init);
    }
}```

### File: src/app/test/test.ts
```typescript
import { Component, NgModule } from '@angular/core';
import { OnInit } from '@angular/core';
import { weapons, armors, characters, Weapon } from './test-data'
import { CommonModule } from '@angular/common'
import { range } from 'rxjs';
import { FormsModule } from '@angular/forms'

@Component({
  selector: 'app-test',
  imports: [CommonModule, FormsModule],
  templateUrl: './test.html',
  styleUrl: './test.css',
})
export class Test implements OnInit {

  public weaponsData: Weapon[] = [];

  public headerValue: string = "";

  constructor() {}

  ngOnInit() { 
  }

}
```

### File: src/app/test/test.html
```typescript

<input type="text" [(ngModel)]="headerValue">
<h1>{{ headerValue }}</h1>```

### File: src/app/test/test-data.ts
```typescript
export interface Weapon { 
  id: number,
  name: string,
  damage: number
}

export interface Armor { 
  id: number,
  name: string,
  defense: number
}

export interface Character { 
  id: number,
  name: string,
  weapon: Weapon,
  armor: Armor
}

export const weapons : Weapon[] = [
  { id: 0, name: 'Sword', damage: 10 },
  { id: 1, name: 'Spear', damage: 8 },
  { id: 2, name: 'Bow', damage: 5 }
];

export const armors : Armor[] = [
  { id: 0, name: 'Light', defense: 1 }, 
  {id: 1, name: 'Medium', defense: 2 },
  {id: 2, name: 'Heavy', defense: 4 }
]

export const characters: Character[] = [
  { id: 0, name: 'Christophus', weapon: weapons[0], armor: armors[1] },
  { id: 1, name: 'Terry', weapon: weapons[2], armor: armors[0] }
]```

### File: src/app/lobby/lobby.html
```typescript
  <main>

        <div id="account-create-main-container">
            <div id="account-create-window-container"> 


                @for (room of (rooms$ | async) ?? []; track room.id) {
                    <div 
                        [id]="'chat-room-' + room.id"
                        class="chatroom-button-container"
                        (click)="goToRoom(room.id)">

                        <div class="chatroom-title-text">
                            {{ room.name }}
                        </div>

                        <a class="room-bg-link">
                            <img [src]="'images/ChatRooms/' + room.pngFilePath">
                        </a>

                        <div class="chat-data-container">

                            <div class="amount-allowed-text">
                                {{ room.currentCount }} / {{ room.maxCatsAllowed }}
                            </div>

                            <div class="cats-in-room-container">
                                <ul>
                                    <li class="profile-pics-li">
                                        <!-- profile mini pics go here -->
                                    </li>
                                </ul>
                            </div>

                        </div>
                    </div>
                }

                <div id="logout-text" class="clickable-logout" (click)="onLogout()">Logout</div>              

            </div>
        </div>

    </main>

```

### File: src/app/lobby/lobby.ts
```typescript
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
}```

### File: src/app/app.config.ts
```typescript
import { ApplicationConfig } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http'; // 1. Add withInterceptors
import { routes } from './app.routes';
import { authInterceptor } from '../interceptors/auth.interceptor'; // 2. Import your interceptor

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(routes),
    provideHttpClient(withInterceptors([authInterceptor])) // 3. Register it here
  ]
};```

### File: src/app/app.html
```typescript
<router-outlet />```

### File: src/app/config/api.config.ts
```typescript
export const API_CONFIG = {
  // Switch this single line when your local Wi-Fi router assigns a new IP!
  baseUrl: 'http://192.168.1.172:5189'
};```

### File: src/app/app.routes.ts
```typescript
import { Routes } from '@angular/router';
import { AccountCreate } from './account-create/account-create'
import { Login } from './login/login'
import { Lobby } from './lobby/lobby'
import { Inchat } from './inchat/inchat'
import { Test } from './test/test'

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },

  { path: 'account-create', component: AccountCreate },
  { path: 'login', component: Login }, 
  { path: 'lobby', component: Lobby },
  { path: 'inchat/:id', component: Inchat },
  { path: 'test', component: Test },

  { path: '**', redirectTo: 'login' }
];```

### File: src/app/data/data.ts
```typescript

export interface CatFood {
  id: number;
  name: string;
  description: string;
  pngFilePath: string;
}

export interface ChatRoom { 
  id: number;
  name: string;
  pngFilePath: string;
  maxCats: number;
}

export const favoriteFoods: CatFood[] = [
    { id: 1, name: 'Dry Cat Food', description: 'Just a handful of dry cat food for you.', pngFilePath: 'Img_CatFoodPics_1_DryCatFood.png' },
    { id: 2, name: 'Squirrel', description: 'The noble squirrel.', pngFilePath: 'Img_CatFoodPics_2_Squirrel.png' },
    { id: 3, name: 'Bird', description: 'This cat likes to eat birds.', pngFilePath: 'Img_CatFoodPics_3_Bird.png' },
    { id: 4, name: 'Tuna', description: 'A can of tuna.', pngFilePath: 'Img_CatFoodPics_4_Tuna.png' },
    { id: 5, name: 'Nya Mix', description: 'Brand name premium Nya Mix.', pngFilePath: 'Img_CatFoodPics_5_NyaMix.png' },
    { id: 6, name: 'Field Mouse', description: "Crafty lil' fellers aren't they?", pngFilePath: 'Img_CatFoodPics_6_FieldMouse.png' }
];

export const chatRooms: ChatRoom[] = [
  { id: 1, 
    name: 'The Scratching Post', 
    pngFilePath: 'img_chatrooms_thescratchingpost.png',
    maxCats: 5
  },
  { id: 2,
    name: 'The Closet',
    pngFilePath: 'img_chatrooms_thecloset.png', 
    maxCats: 2
  }
];

```

### File: src/app/account-create/account-create.html
```typescript

<main>
  <div id="account-create-main-container">
    <div id="account-create-window-container"> 


      <form #accountForm="ngForm" (ngSubmit)="onAccountCreate(accountForm)">

        <div class="input-container" id="select-gender-container">
          <label class="title-label" for="select-gender">I am:
            <select id="select-gender" name="Gender" ngModel="0">
                <option value="0">Male</option>
                <option value="1">Female</option>
            </select>
          </label>
        </div>

        <div id="form-main-entries-to-enter">
          <div class="input-container">
            <label class="title-label" for="acc-cre-email">Email:</label>
            <input id="acc-cre-email" type="email" name="Email" placeholder="meowmixthethird@gmail.com" ngModel />
          </div>
          <div class="input-container">
            <label class="title-label" for="acc-cre-alias">Alias:</label>
            <input id="acc-cre-alias" type="text" name="LoginAlias" placeholder="Meowmix III" ngModel />
          </div>
          <div class="input-container">
            <label class="title-label" for="acc-cre-password">Password:</label>
            <input id="acc-cre-password" type="password" name="LoginPasswordStr" placeholder="••••••••" ngModel />
          </div>
          <div class="input-container">
            <label class="title-label" for="acc-cre-password_retyped">Retype Password:</label>
            <input id="acc-cre-password_retyped" type="password" name="loginpassword_retyped" placeholder="••••••••" ngModel />
          </div>
        </div>



      <div class="images-container">
        <img [src]="accountService.getCatProfilePicPath(selectedProfilePicId)" alt="Profile Pic">
      </div>

      <div class="select-the-best-container">
        <label class="title-label" for="select-profile-pic">My cat appearance:
          <select id="select-profile-pic" name="ProfilePicId" [(ngModel)]="selectedProfilePicId">
            <optgroup label="Male Cats">
              @for (id of [0,1,2,3,4,5,6]; track id) {
                <option [value]="id">Male Cat {{ id + 1 }}</option>
              }
            </optgroup>
            <optgroup label="Female Cats">
              @for (id of [7,8,9,10,11,12,13]; track id) {
                <option [value]="id">Female Cat {{ id - 6 }}</option>
              }
            </optgroup>
          </select>
        </label>
      </div>

      
        <div class="images-container">
          <img [src]="'images/BestFoods/' + selectedFood.pngFilePath" [alt]="selectedFood.name">
        </div>
        <div class="select-the-best-container">
          <label class="title-label" for="select-best-food">My favorite food is:

                                                          <!-- I'm confused at htis part, this owuld require some practice would it not 
                                                              to get right? -->
            <select id="select-best-food" name="bestFood" [ngModel]="selectedFood.id" (change)="onFoodChange($event)">
              @for (food of favoriteFoods; track food.id) {
                <option [value]="food.id">{{ food.name }}</option>
              }
            </select>
          </label>
        </div>

        <div class="input-container">
          <label class="title-label" for="my-saying">Your saying:</label>
          <textarea id="my-saying" name="Saying" rows="4" maxlength="85" spellcheck="false" ngModel>Input your saying here.</textarea>
        </div>



        <div class="buttons-container" id="create-button-container">
                                                                <!-- Except this input does'nt have an ngModel interesting...
                                                                  The submit type doens't need an ngModule or something
                                                                    perhaps because ti's part of ngForm technically or....? -->
            <input class="buttons" id="create-button" type="submit" value="Create">
        </div>
      </form>

    </div>
  </div>
</main>```

### File: src/app/account-create/account-create.ts
```typescript

// Import angular core, needed in every Component?
import { Component } from '@angular/core';
// FormsModule and NgForm to be used within account-create.html?
import { FormsModule, NgForm } from '@angular/forms';
// Angular router, the constructor seems to use dependency injection and we 
  // inject the router, but I don't see us actually using the router in this script, don't
  // know why we import it?
import { Router } from '@angular/router';
// AccountService has the createNewAccount method that we use to send the 
  // httppost request to the backend: return this.http.post<any>(this.apiUrl, formData, { withCredentials: true });
  // it takes formData as an argument.
import { AccountService } from '../services/account';
import { favoriteFoods, CatFood } from '../data/data';



export interface ProfileCreateDTO {
  Email: string;
  LoginAlias: string;
  LoginPasswordStr: string;
  Gender: number;
  ProfilePicId: number;
  FavoriteFoodId: number;
  Saying: string;
}

export interface AccountCreatePayload {
  profileCreateDTO: ProfileCreateDTO;
}

@Component({
  selector: 'app-account-create',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './account-create.html',
  styleUrl: './account-create.css',
})
export class AccountCreate {

// 1. Point your class property directly at the imported database file
  favoriteFoods: CatFood[] = favoriteFoods;

  selectedProfilePicId: number = 0; 
  // 2. This works perfectly now because 'this.favoriteFoods' is populated!
  selectedFood: CatFood = this.favoriteFoods[2]; 

  constructor(
    public accountService: AccountService,
    private router: Router
  ) {
    console.log('Hello world from account-create!');
  }

  // onFoodChange is probably used with account-create.html? So we basically in Angular create event
    // functions and then use these event functions within our input html elements?
  onFoodChange(event: Event): void {
    const selectElement = event.target as HTMLSelectElement;
    const foodId = parseInt(selectElement.value, 10);
    const match = this.favoriteFoods.find(f => f.id === foodId);
    if (match) {
      this.selectedFood = match;
    }
  }

  // another event, probably we could find this used in our html again?
  onSelectProfilePic(): void {
    console.log('Profile picture selection modal toggled.');
  }

  // On account create probably used within our html....
    // So I'm supposing how Angular works is that we create these event
    // methods and then place them like (onAccountCreate) or something 
    // similar within our associated html file for our components?
  onAccountCreate(form: NgForm): void {
    const formValues = form.value;

    // Flattened layout matches your [FromBody] ProfileDTO expectations exactly
    const profileDto: ProfileCreateDTO = {
      Email: formValues.Email || '',
      LoginAlias: formValues.LoginAlias || '',
      LoginPasswordStr: formValues.LoginPasswordStr || '',
      Gender: parseInt(formValues.Gender, 10) || 0, 
      ProfilePicId: this.selectedProfilePicId,
      FavoriteFoodId: this.selectedFood.id,
      Saying: formValues.Saying
    };

    console.log('Shipping flat payload directly to API:', profileDto);

    this.accountService.sendHttpPostFromFormData('Profile', profileDto).subscribe({
      next: (response: any) => {
        console.log('Account created smoothly!', response);
        this.router.navigate(['login']);
      },
      error: (err: any) => {
        console.error('Account creation error:', err);
      }
    });
  }

}


```

### File: src/app/models/food.model.ts
```typescript
export interface CatFood {
  id: number;
  description: string;
  name: string;
  pngFilePath: string;
}```

### File: src/app/app.ts
```typescript
import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Router } from '@angular/router'

@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('Catchat.Client');

  constructor(private router : Router) { 
  }
}
```

### File: src/app/inchat/inchat.ts
```typescript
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




}```

### File: src/app/inchat/inchat.html
```typescript
<main>

  <div id="account-create-window-container">

    <!-- TOP BAR -->
    <div id="top-bar">

      <input
        id="back-button"
        class="basic-button-styling"
        type="button"
        (click)="leaveRoom()"
      >

      <div id="top-bar-in-room-text">
        In Room:
      </div>

      <div id="top-bar-in-room-profile-images-container">

        @for (cat of catSlots; track $index) {
          <img
            class="top-bar-profile-image"
            src="images/catprofilepics/Male/Img_CatProfPics_Male_1.png"
          >
        }

      </div>

    </div>

    <div id="container" #chatContainer>

      @for (message of messages(); track message.messageId) { 

        @if (userAlias() === message.sendingAlias) { 
          <div class="message-base-styling message-incoming">
            <img class="message-profile-pic"
                [src]="accountService.getCatProfilePicPath(message.profilePicId)">
            <div class="message-window-bubble message-window-bubble-incoming">
              <div class="message-text">
                {{ message.messageText }}
              </div>
            </div>

          </div>
        } @else { 
          <div class="message-base-styling message-outgoing">
            <!-- <a href="#"> -->
              <img class="message-profile-pic"
                  [src]="accountService.getCatProfilePicPath(message.profilePicId)">
            <!-- </a> -->
            <div class="message-window-bubble message-window-bubble-outgoing">
              <div class="message-text">
                {{ message.messageText }}
              </div>
            </div>
          </div>
        }

      }
      
    </div>


    <!-- BOTTOM BAR -->
    <div id="bottom-bar">

      <input
        [(ngModel)]="draftMessageSignal"
        id="message-input"
        type="text"
        placeholder="Type a message..."
      >

      <button
        class="message-input-buttons basic-button-styling"
        id="emoji-button"
      >
        Emo
      </button>

      <button
        class="message-input-buttons basic-button-styling"
        id="send-button"
        (click)="sendMessage(draftMessageSignal())"
      >
        Send
      </button>

    </div>

  </div>

</main>


<!-- DO NOT DELETE THIS CODE YET UNTIL WE IMPLEMENT MODERATOR MESSAGES!!! -->

<!-- 



      <div class="message-base-styling message-moderator">
        <img class="message-profile-pic">

        <div class="message-window-bubble message-window-bubble-incoming">
          <div class="message-text">
            Space Kitty has entered the chat.
          </div>
        </div>
      </div>

      <div class="message-base-styling message-outgoing">
        <img class="message-profile-pic"
             src="images/catprofilepics/Female/Img_CatProfPics_Fem_1.png">

        <div class="message-window-bubble message-window-bubble-outgoing">
          <div class="message-text">
            Here is a much longer message to show that you can send much much longer messages as well!
          </div>
        </div>
      </div>

      <div class="message-base-styling message-outgoing">
        <img class="message-profile-pic"
             src="images/catprofilepics/Female/Img_CatProfPics_Fem_7.png">

        <div class="message-window-bubble message-window-bubble-outgoing">
          <div class="message-text">
            ...and here is an even longer message and this will be testing out just how long we can really go when we're writing messages.
          </div>
        </div>
      </div>

      <div class="message-base-styling message-moderator">
        <img class="message-profile-pic">

        <div class="message-window-bubble message-window-bubble-incoming">
          <div class="message-text">
            This moderator message should get bigger enough and all that.
          </div>
        </div>
      </div> -->









<!-- 

<main>
    
    <div id="account-create-window-container">
        <div id="top-bar">
            <input id="back-button" class="basic-button-styling" type="button">
            <div id="top-bar-in-room-text">In Room:</div>
            <div id="top-bar-in-room-profile-images-container">
            @for (cat of catSlots; track $index) {
                <img class="top-bar-profile-image"
                    src="images/catprofilepics/Male/Img_CatProfPics_Male_1.png">
            }
            </div>
        </div>
        

        <div id="container">
             
            <div class="message-base-styling message-incoming" id="message-1">
                <a href="#"><img class="message-profile-pic" src="../images/catprofilepics/Male/Img_CatProfPics_Male_1.png"></a>
                <div class="message-window-bubble message-window-bubble-incoming">
                    <div class="message-text">Hello, this is a message. I'm making this message intentionally long so that we can test line spacing expansion.</div>
                </div>
            </div>

            <div class="message-base-styling message-outgoing" id="message-2">
                <img class="message-profile-pic" src="../images/catprofilepics/Female/Img_CatProfPics_Fem_5.png">
                <div class="message-window-bubble message-window-bubble-outgoing">
                    <div class="message-text">Hallo this is the other cat</div>
                </div>
            </div>

            <div class="message-base-styling message-moderator" id="message-3">
                <img class="message-profile-pic">
                <div class="message-window-bubble message-window-bubble-incoming">
                    <div class="message-text">Space Kitty has entered the chat.</div>
                </div>
            </div>

            <div class="message-base-styling message-outgoing" id="message-4">
                <img class="message-profile-pic" src="../images/catprofilepics/Female/Img_CatProfPics_Fem_1.png">
                <div class="message-window-bubble message-window-bubble-outgoing">
                    <div class="message-text">Here is a much longer message to show that you can send much much longer messages as well!</div>
                </div>
            </div>

            <div class="message-base-styling message-outgoing" id="message-5">
                <img class="message-profile-pic" src="../images/catprofilepics/Female/Img_CatProfPics_Fem_7.png">
                <div class="message-window-bubble message-window-bubble-outgoing">
                    <div class="message-text">...and here is an even longer message and this will be testing out just how long we can really go when we're writing messages. Long long long this one should be much longer than the others!</div>
                </div>
            </div>

            <div class="message-base-styling message-moderator" id="message-6">
                <img class="message-profile-pic">
                <div class="message-window-bubble message-window-bubble-incoming">
                    <div class="message-text">This moderator message should get bigger enough and all that.</div>
                </div>
            </div> 
            
            
        </div>
        

        <div id="bottom-bar">
            <input id="message-input" type="text" placeholder="Type a message...">
            <button class="message-input-buttons basic-button-styling" id="emoji-button">Emo</button>
            <button class="message-input-buttons basic-button-styling" id="send-button">Send</button>
        </div>
    

    </div>

</main> -->




                <!-- <a href="#"><img class="top-bar-profile-image" src="../images/catprofilepics/Female/Img_CatProfPics_Fem_5.png"></a>
                <a href="#"><img class="top-bar-profile-image" src="../images/catprofilepics/Female/Img_CatProfPics_Fem_1.png"></a>
                <a href="#"><img class="top-bar-profile-image" src="../images/catprofilepics/Female/Img_CatProfPics_Fem_7.png"></a> -->```

### File: src/app/guards/auth.guard.ts
```typescript
```

### File: src/app/services/account.ts
```typescript
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { jwtDecode } from 'jwt-decode';
import { API_CONFIG } from '../config/api.config';

@Injectable({
  providedIn: 'root'
})
export class AccountService {
  
  private apiUrl = `${API_CONFIG.baseUrl}/api`;
  
  // Tracks whether the application currently recognizes an authenticated state in memory
  private _isUserAuthenticated = false;

  constructor(private http: HttpClient) { }

  /**
   * Returns the current in-memory authentication status. 
   * Checked dynamically by the Route Guard.
   */
  public isAuthenticated(): boolean {
    return this._isUserAuthenticated;
  }

  /**
   * Sets the authentication flag to true. Call this when a login form 
   * submission successfully returns a valid JWT from the server.
   */
  public setAuthenticated(status: boolean): void {
    this._isUserAuthenticated = status;
  }

  /**
   * Re-evaluates an existing JWT on a hard page refresh to restore 
   * user state flags without forcing a re-login.
   */
  public restoreSessionFromToken(token: string): void {
    try {
      const decoded: any = jwtDecode(token);
      
      // If the token decodes and contains our signature user alias, restore session
      if (decoded && decoded.unique_name) {
        this._isUserAuthenticated = true;
        console.log(`[Account Service] Session successfully restored for alias: ${decoded.unique_name}`);
      }
    } catch (error) {
      console.error('[Account Service] Failed to restore session. Token is invalid or malformed.', error);
      this._isUserAuthenticated = false;
      localStorage.removeItem('catchat_jwt_token'); // Clear the corrupt token
    }
  }

  sendHttpPostFromFormData(endpoint: string, formData: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/${endpoint}`, formData, { withCredentials: true });
  }

  getUsersCatAlias(): string | null { 
    const jwttoken: string | null = localStorage.getItem('catchat_jwt_token');
 
    if (jwttoken === null) { 
      console.error('jwttoken is NULL!');
      return null;
    }

    try { 
      const decodedToken: any = jwtDecode(jwttoken);
      console.log(`decodedToken.unique_name`, decodedToken.unique_name);
      return decodedToken.unique_name;
    } catch (error) { 
      console.error('Error in running jwtDecode()!');
      return null;
    }
  }

  getUsersProfilePicId(): string | null { 
    const jwttoken: string | null = localStorage.getItem('catchat_jwt_token');
 
    if (jwttoken === null) { 
      console.error('jwttoken is NULL!');
      return null;
    }

    try { 
      const decodedToken: any = jwtDecode(jwttoken);
      console.log('DECODED TOKEN HERE', decodedToken.profile_pic_id);

      const profile_pic_id_str = decodedToken.profile_pic_id.toString();
      return profile_pic_id_str;
    } catch (error) { 
      console.error('Error in running jwtDecode()!');
      return null;
    }
  }

  getCatProfilePicPath(profilePicId: any): string {
    const numericId = Number(profilePicId);
    const baseDir = 'images/catprofilepics';

    if (numericId >= 0 && numericId <= 6) {
      const fileNumber = numericId + 1;
      return `${baseDir}/Male/Img_CatProfPics_Male_${fileNumber}.png`;
    }

    if (numericId >= 7 && numericId <= 13) {
      const fileNumber = (numericId - 7) + 1;
      return `${baseDir}/Female/Img_CatProfPics_Fem_${fileNumber}.png`;
    }

    console.error(`Invalid profilePicId: ${numericId}. Defaulting to Male 1.`);
    return `${baseDir}/Male/Img_CatProfPics_Male_1.png`;
  }
}```

### File: src/app/services/inchat.ts
```typescript
import { Injectable } from '@angular/core'
import { HttpClient } from '@angular/common/http'
import { Observable } from 'rxjs'
import { API_CONFIG } from '../config/api.config';

@Injectable({
    providedIn: 'root'
})
export class InChatService { 

    private apiUrl = `${API_CONFIG.baseUrl}/api/Messages/room`;

    constructor(private httpClient: HttpClient) { }

    getAllMessages(roomId: string): Observable<any[]> { 
        const fullUrl = `${this.apiUrl}/${roomId}`;
        console.log(`fullUrl: ${fullUrl}`);
        return this.httpClient.get<any[]>(fullUrl);
    }


}
```

### File: src/app/services/signalrservice.ts
```typescript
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
}```

### File: src/app/login/login.ts
```typescript
import { Component } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms'; // 1. Import FormsModule here
import { AccountService } from '../services/account';
import { Router } from '@angular/router'
import { SignalRService } from '../services/signalrservice'
import { RouterModule } from '@angular/router';

  export interface ProfileLoginDTO { 
    LoginAlias: string,
    LoginPasswordStr: string
  }

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  
  constructor(
    private accountService: AccountService, 
    private router: Router,
    private signalRService: SignalRService
  ) {}

  // 3. Methods go INSIDE the class, without the 'function' keyword
  onAccountLogin(form: NgForm): void { 
    const formValues = form.value;
    
    const profileLoginDTO: ProfileLoginDTO = { 
      LoginAlias: formValues.loginalias || '',
      LoginPasswordStr: formValues.password || ''
    };


    this.accountService.sendHttpPostFromFormData('Auth/Login', profileLoginDTO).subscribe({
      next: async (response: any) => {
        console.log('Account logged in smoothly!', response);

        localStorage.setItem('catchat_jwt_token', response.token);

        try { 
          await this.signalRService.initConnection(response.token);
        } catch (err) { 
          console.error(err);
        }


        console.log('Testing getting back the users jwt token decoded:');
        const testReturnStr = this.accountService.getUsersCatAlias();



        this.router.navigate(['/lobby']);
      },
      error: (err: any) => {
        console.error('Account creation error:', err);
      }
    });

  }

}```

### File: src/app/login/login.html
```typescript

<main>
    <div id="account-create-main-container">
        <div id="account-create-window-container"> 

            <div id="logo-container">Catchat</div>

            <form #loginForm="ngForm" (ngSubmit)="onAccountLogin(loginForm)">
                
                <div class="input-container">
                    <label class="title-label title-label-on-loginscreen"  for="acc-log-loginalias">My Alias:</label>
                    <input id="acc-log-loginalias" type="text" name="loginalias" placeholder="Meowmix III" ngModel />
                </div>

                <div class="input-container">
                    <label class="title-label title-label-on-loginscreen" for="acc-log-password">Password:</label>
                    <input id="acc-log-password" type="password" name="password" placeholder="••••••••" ngModel />
                </div>

                <input id="login-button" type="submit" value="Login">
            </form>

          
            <a routerLink="/account-create" class="bottom-links">Create new account.</a>

            
         <!-- Fix these links later: 
            <a asp-controller="Account" asp-action="RegisterNewAccount" class="bottom-links">Create new account.</a>
            <a asp-controller="Account" asp-action="ForgotPassword" class="bottom-links">I forgot my password!</a>

            -->

        </div>
    </div>
</main>```

### File: src/interceptors/auth.interceptor.ts
```typescript
import { HttpInterceptorFn } from '@angular/common/http';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const token = localStorage.getItem('catchat_jwt_token');
  
  if (token) {
    // Clone the request and add the authorization header
    const cloned = req.clone({
      headers: req.headers.set('Authorization', `Bearer ${token}`)
    });
    return next(cloned);
  }
  
  return next(req);
};```

