export class ChatRoom { 
    id: string = '';                // Guid so string
    name: string = '';
    chatroomlobbypicid: number = 0;
    maxcatsallowed : number = 0;

    constructor(init?: Partial<ChatRoom>) { 
        Object.assign(this, init);
    }
}