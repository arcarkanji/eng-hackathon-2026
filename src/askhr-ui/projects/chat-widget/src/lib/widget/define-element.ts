import { Injector } from '@angular/core';
import { createCustomElement } from '@angular/elements';
import { WidgetRootComponent } from './widget-root.component';

/**
 * Registers the <askhr-chat> custom element from the library's WidgetRootComponent.
 * Hosts call this once after createApplication(), passing the app injector. The
 * guard makes repeat calls a no-op so re-bootstrapping never throws.
 */
export function defineAskHrChatElement(injector: Injector, tag = 'askhr-chat'): void {
  if (customElements.get(tag)) {
    return;
  }
  const element = createCustomElement(WidgetRootComponent, { injector });
  customElements.define(tag, element);
}
