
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

