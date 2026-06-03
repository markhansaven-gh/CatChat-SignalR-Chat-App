export class ProfilePic { 

    id: number = 0;
    gender: number = 0;
    index: number = 0;

    constructor(init?: Partial<ProfilePic>) { 
        Object.assign(this, init);
    }
}