import { Routes } from '@angular/router';
import { ChatComponent } from 'chat-widget';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'chat' },
  {
    path: 'login',
    loadComponent: () => import('./features/login/login.component').then((m) => m.LoginComponent)
  },
  {
    path: 'chat',
    canActivate: [authGuard],
    component: ChatComponent
  },
  { path: '**', redirectTo: 'chat' }
];
