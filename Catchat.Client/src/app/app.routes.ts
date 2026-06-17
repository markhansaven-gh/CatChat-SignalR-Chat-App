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
];