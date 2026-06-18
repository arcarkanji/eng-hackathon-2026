import { Routes } from '@angular/router';
import { ChatComponent } from '../chat/chat.component';

/**
 * Widget routes use eagerly-imported components (no lazy loadComponent) so the whole
 * app ships in a single bundle. Lazy chunks would be fetched relative to the host
 * page's origin and break when the widget is embedded cross-origin.
 *
 * The widget has no login route or auth guard: the host page owns authentication and
 * hands the session to the widget (see WidgetRootComponent SSO handoff), so the chat
 * is the only view.
 */
export const chatWidgetRoutes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'chat' },
  { path: 'chat', component: ChatComponent },
  { path: '**', redirectTo: 'chat' }
];
