
export class ChatRoomLobbyPic { 

    id: number = 0;
    name: string = '';
    index: number = 0;

    constructor(init?: Partial<ChatRoomLobbyPic>) { 
        Object.assign(this, init);
    }
}