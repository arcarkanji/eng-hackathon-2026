# chat-widget

The AskHR chat experience packaged as a reusable Angular library. It bundles the
chat UI, the ask/auth services, models, the auth HTTP interceptor, and an
embeddable `<askhr-chat>` custom element. Any Angular app can import the pieces it
needs; any HTML page can drop in the custom element.

The host page owns authentication. The library never renders its own login screen —
it either reads an existing session or performs a silent single sign-on handoff
from host-provided credentials.

## Public API

```ts
import {
  ChatComponent,
  MessageBubbleComponent,
  CitationListComponent,
  WidgetRootComponent,
  AskService,
  AuthService,
  authInterceptor,
  chatWidgetRoutes,
  setApiBaseUrl,
  runtimeConfig,
  defineAskHrChatElement,
} from 'chat-widget';
// plus all models from chat.models / login.models (AskResponse, ChatMessage, Citation,
// LoginRequest, LoginResponse, AuthSession, ...)
```

## Configuration

The library has no compiled-in API URL. Point it at your backend once at startup:

```ts
setApiBaseUrl('https://your-api/api');
```

For the custom element, set the `api-base` attribute instead (see below). A trailing
slash is trimmed automatically.

## Usage A — Angular host app (npm import)

The host owns login, route guards, and HTTP setup; the library provides the chat
surface, services, models, and interceptor.

```ts
// app.config.ts
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { authInterceptor } from 'chat-widget';

providers: [
  provideHttpClient(withInterceptors([authInterceptor])),
];
```

```ts
// app.routes.ts
import { ChatComponent, setApiBaseUrl } from 'chat-widget';

setApiBaseUrl('https://your-api/api'); // call once at bootstrap

export const routes = [
  { path: 'chat', canActivate: [yourAuthGuard], component: ChatComponent },
];
```

### Building / installing

In this workspace the root `tsconfig.json` maps `chat-widget` to the built output
(`dist/chat-widget`), so build the library before building or serving the app:

```bash
ng build chat-widget   # required before building/serving the consuming app
ng build               # or: npm start
```

For an external Angular project, pack the built library and install the tarball:

```bash
cd dist/chat-widget && npm pack       # -> chat-widget-0.0.1.tgz
# in the host project:
npm install ../path/chat-widget-0.0.1.tgz
```

## Usage B — Any HTML page (`<askhr-chat>` custom element)

Build the framework-agnostic element bundle from the library:

```bash
ng run askhr-ui:widget
# -> dist/askhr-widget/browser/{main.js, polyfills.js, styles.css}
```

Drop the three files on any page and use the element:

```html
<link rel="stylesheet" href="askhr-widget/styles.css" />
<script src="askhr-widget/polyfills.js" type="module"></script>
<script src="askhr-widget/main.js" type="module"></script>

<askhr-chat
  api-base="https://your-api/api"
  user="alice@company.com"
  secret="<host-issued-secret>"></askhr-chat>
```

| Attribute  | Purpose                                                                             |
| ---------- | ----------------------------------------------------------------------------------- |
| `api-base` | Backend base URL (e.g. `https://your-api/api`).                                     |
| `user`     | Host-authenticated identity used for the silent SSO handoff.                        |
| `secret`   | Credential paired with `user` for the SSO login. Omit if a session already exists.  |

The element renders a floating launcher plus a slide-out panel using Shadow DOM, so
host-page CSS cannot leak in or out. Design tokens live on the element's `:host`;
only the web font is loaded globally via `styles.css`.

To register the element from your own bootstrap instead of the prebuilt bundle:

```ts
import { defineAskHrChatElement } from 'chat-widget';
const app = await createApplication({ providers: [/* router + http */] });
defineAskHrChatElement(app.injector); // defines <askhr-chat>; repeat calls are a no-op
```
