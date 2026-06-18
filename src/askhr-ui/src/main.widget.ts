import 'zone.js';
import { provideZoneChangeDetection } from '@angular/core';
import { createApplication } from '@angular/platform-browser';
import { provideRouter, withHashLocation, withDisabledInitialNavigation } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';

import { chatWidgetRoutes, authInterceptor, defineAskHrChatElement } from 'chat-widget';

/**
 * Widget entry point. Bootstraps the AskHR chat-widget library as a
 * framework-agnostic custom element <askhr-chat> so it can be embedded in any
 * host page. Hash-based routing keeps internal navigation from rewriting the
 * host page's path.
 */
(async () => {
  const app = await createApplication({
    providers: [
      provideZoneChangeDetection({ eventCoalescing: true }),
      provideRouter(chatWidgetRoutes, withHashLocation(), withDisabledInitialNavigation()),
      provideHttpClient(withInterceptors([authInterceptor]))
    ]
  });

  defineAskHrChatElement(app.injector);
})().catch((err) => console.error('[askhr-chat] failed to initialize', err));
