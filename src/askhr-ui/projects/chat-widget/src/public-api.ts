/*
 * Public API Surface of chat-widget
 */

// Components
export { ChatComponent } from './lib/chat/chat.component';
export { MessageBubbleComponent } from './lib/chat/message-bubble.component';
export { CitationListComponent } from './lib/chat/citation-list.component';
export { WidgetRootComponent } from './lib/widget/widget-root.component';

// Services
export { AskService } from './lib/core/services/ask.service';
export { AuthService } from './lib/core/services/auth.service';

// HTTP / routing / config
export { authInterceptor } from './lib/core/interceptors/auth.interceptor';
export { chatWidgetRoutes } from './lib/widget/chat-widget.routes';
export { setApiBaseUrl, runtimeConfig } from './lib/core/app-config';

// Custom element registration
export { defineAskHrChatElement } from './lib/widget/define-element';

// Models
export * from './lib/core/models/chat.models';
export * from './lib/core/models/login.models';
