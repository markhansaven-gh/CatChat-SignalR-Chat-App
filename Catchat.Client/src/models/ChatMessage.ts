export class ChatMessage { 
    id: string = '';            // Guid so string
    chatRoomId: string = '';    // Guid so string
    profileId: string = '';     // Guid so string
    datetimeSent: Date = new Date();
    message: string = '';

    constructor(init?: Partial<ChatMessage>) { 
        Object.assign(this, init);
    }
}