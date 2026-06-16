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
]