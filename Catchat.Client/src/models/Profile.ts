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
}