import { Routes } from '@angular/router';
import { AccountCreate } from './account-create/account-create'
import { Login } from './login/login'
import { Lobby } from './lobby/lobby'

export const routes: Routes = [
  // This makes http://localhost:4200/account-create load your component
  { path: 'account-create', component: AccountCreate },
  { path: 'login', component: Login }, 
  { path: 'lobby', component: Lobby }
];