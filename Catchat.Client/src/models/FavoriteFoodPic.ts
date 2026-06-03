export class FavoriteFoodPic { 
    id: number      = 0;
    index: number   = 0;

    constructor(init?: Partial<FavoriteFoodPic>) { 
        Object.assign(this, init);
    }
}