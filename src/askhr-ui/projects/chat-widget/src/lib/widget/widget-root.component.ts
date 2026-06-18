import { Component, Input, OnInit, ViewEncapsulation, inject, signal } from '@angular/core';
import { Router, RouterOutlet } from '@angular/router';
import { setApiBaseUrl } from '../core/app-config';
import { AuthService } from '../core/services/auth.service';

/**
 * Root component for the embeddable <askhr-chat> custom element.
 *
 * Renders a floating launcher button + slide-out panel (Intercom/Copilot style)
 * that wraps the existing login -> chat flow. The host page only drops in
 * <askhr-chat> and gets the whole embedded assistant.
 *
 * Uses ShadowDom encapsulation so the host page's CSS can't leak in (and the
 * widget's can't leak out). Angular's shared styles host clones the app's
 * component styles into this shadow root, and the design tokens defined on the
 * askhr-chat host inherit across the shadow boundary via CSS custom properties.
 *
 * The panel is toggled with CSS visibility (not *ngIf), so the chat component
 * stays alive while minimized and conversation history is preserved on reopen.
 */
@Component({
  selector: 'askhr-chat-root',
  standalone: true,
  imports: [RouterOutlet],
  encapsulation: ViewEncapsulation.ShadowDom,
  template: `
    <button
      class="askhr-launcher"
      type="button"
      [attr.aria-expanded]="open()"
      aria-label="Open AskHR assistant"
      (click)="toggle()"
    >
      @if (open()) {
        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2"
             stroke-linecap="round" stroke-linejoin="round">
          <path d="M6 6l12 12M18 6L6 18" />
        </svg>
      } @else {
        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"
             stroke-linecap="round" stroke-linejoin="round">
          <path d="M21 11.5a8.38 8.38 0 0 1-8.5 8.5 8.5 8.5 0 0 1-3.8-.9L3 21l1.9-5.7a8.5 8.5 0 0 1-.9-3.8 8.38 8.38 0 0 1 8.5-8.5 8.5 8.5 0 0 1 8.5 8.5z" />
        </svg>
      }
    </button>

    <section class="askhr-panel" [class.open]="open()" role="dialog" aria-label="AskHR assistant">
      <header class="askhr-panel-head">
        <span class="askhr-panel-title">
          <span class="dot"></span> AskHR Assistant
        </span>
        <button class="askhr-icon-btn" type="button" aria-label="Minimize" (click)="close()">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round">
            <path d="M5 12h14" />
          </svg>
        </button>
      </header>
      <div class="askhr-panel-body">
        @if (connecting()) {
          <div class="askhr-connecting">
            <span class="askhr-spinner"></span>
            <p>Connecting to AskHR…</p>
          </div>
        }
        <router-outlet />
      </div>
    </section>
  `,
  styles: [`
    /* Design tokens defined on the host element so they inherit across the Shadow
       DOM boundary into the launcher/panel. Self-contained: no external global
       SCSS is needed to embed the widget. */
    :host {
      --bg: #eef3fb;
      --bg-gradient: radial-gradient(1200px 600px at 100% -10%, #e3edff 0%, rgba(227, 237, 255, 0) 60%),
        radial-gradient(900px 500px at -10% 110%, #e9f4ff 0%, rgba(233, 244, 255, 0) 55%),
        #eef3fb;
      --surface: #ffffff;
      --surface-muted: #f6f9fe;
      --surface-sunken: #eff4fc;

      --primary: #3b76f6;
      --primary-strong: #2f63e0;
      --primary-soft: #e7f0ff;
      --primary-softer: #f1f6ff;

      --accent: #7c9cf5;

      --text: #1a2540;
      --text-muted: #5b6680;
      --text-subtle: #8a93a8;

      --border: #e3eaf5;
      --border-strong: #d3ddec;

      --success: #15a06e;
      --danger: #d64545;
      --danger-soft: #fdeded;

      --radius-xs: 8px;
      --radius-sm: 12px;
      --radius-md: 16px;
      --radius-lg: 22px;
      --radius-pill: 999px;

      --shadow-xs: 0 1px 2px rgba(26, 37, 64, 0.06);
      --shadow-sm: 0 2px 8px rgba(26, 37, 64, 0.07);
      --shadow-md: 0 10px 30px rgba(26, 37, 64, 0.09);
      --shadow-lg: 0 24px 60px rgba(26, 37, 64, 0.14);

      --font-sans: "Inter", -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, Helvetica, Arial, sans-serif;
      --font-display: "Poppins", var(--font-sans);

      --maxw: 880px;

      display: block;
      font-family: var(--font-sans);
      color: var(--text);
      font-size: 15px;
      line-height: 1.5;
      -webkit-font-smoothing: antialiased;
      -moz-osx-font-smoothing: grayscale;
    }
    :host *, :host *::before, :host *::after { box-sizing: border-box; }

    .askhr-launcher {
      position: fixed;
      top: 20px;
      right: 20px;
      z-index: 2147483000;
      width: 56px;
      height: 56px;
      border: 0;
      border-radius: 50%;
      background: linear-gradient(135deg, var(--primary) 0%, var(--primary-strong) 100%);
      color: #fff;
      display: grid;
      place-items: center;
      cursor: pointer;
      box-shadow: var(--shadow-lg);
      transition: transform .15s ease, box-shadow .15s ease;
    }
    .askhr-launcher:hover { transform: translateY(-2px) scale(1.05); }
    .askhr-launcher:focus-visible { outline: 3px solid var(--primary-soft); outline-offset: 2px; }
    .askhr-launcher svg { width: 26px; height: 26px; }

    .askhr-panel {
      position: fixed;
      top: 88px;
      right: 20px;
      z-index: 2147483000;
      width: clamp(420px, 60vw, 900px);
      height: min(820px, calc(100vh - 96px));
      display: flex;
      flex-direction: column;
      background: var(--surface);
      border: 1px solid var(--border);
      border-radius: var(--radius-lg);
      box-shadow: var(--shadow-lg);
      overflow: hidden;
      transform-origin: top right;
      opacity: 0;
      transform: translateY(-10px) scale(.97);
      visibility: hidden;
      pointer-events: none;
      transition: opacity .17s ease, transform .17s ease, visibility .17s;
    }
    .askhr-panel.open {
      opacity: 1;
      transform: none;
      visibility: visible;
      pointer-events: auto;
    }

    .askhr-panel-head {
      flex: none;
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding: .7rem .55rem .7rem .95rem;
      background: linear-gradient(135deg, var(--primary) 0%, var(--primary-strong) 100%);
      color: #fff;
    }
    .askhr-panel-title {
      display: flex;
      align-items: center;
      gap: .55rem;
      font-family: var(--font-display);
      font-weight: 600;
      font-size: .98rem;
    }
    .askhr-panel-title .dot {
      width: 8px;
      height: 8px;
      border-radius: 50%;
      background: #7ef0bf;
      box-shadow: 0 0 0 3px rgba(126, 240, 191, .25);
    }
    .askhr-icon-btn {
      width: 30px;
      height: 30px;
      border: 0;
      border-radius: 8px;
      background: rgba(255, 255, 255, .16);
      color: #fff;
      cursor: pointer;
      display: grid;
      place-items: center;
    }
    .askhr-icon-btn:hover { background: rgba(255, 255, 255, .28); }
    .askhr-icon-btn svg { width: 18px; height: 18px; }

    .askhr-panel-body {
      flex: 1 1 auto;
      min-height: 0;
      background: var(--bg-gradient);
      position: relative;
    }

    .askhr-connecting {
      position: absolute;
      inset: 0;
      z-index: 2;
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      gap: .9rem;
      background: var(--bg-gradient);
      color: var(--text-muted);
      font-size: .95rem;
    }
    .askhr-spinner {
      width: 30px;
      height: 30px;
      border-radius: 50%;
      border: 3px solid var(--primary-soft);
      border-top-color: var(--primary);
      animation: askhr-spin .7s linear infinite;
    }
    @keyframes askhr-spin { to { transform: rotate(360deg); } }

    /* The embedded login/chat views were built to fill the viewport; here they
       must fill the panel instead. */
    .askhr-panel-body app-login,
    .askhr-panel-body app-chat { display: block; height: 100%; }
    .askhr-panel-body .login-page { min-height: 100% !important; height: 100%; padding: 1.25rem; }

    @media (max-width: 480px) {
      .askhr-panel {
        top: 0; right: 0; bottom: 0; left: 0;
        width: auto; height: auto;
        border: 0; border-radius: 0;
      }
    }
  `]
})
export class WidgetRootComponent implements OnInit {
  private readonly router = inject(Router);
  private readonly auth = inject(AuthService);

  readonly open = signal(false);
  readonly connecting = signal(false);

  /** Set via the `api-base` attribute on the custom element. */
  @Input()
  set apiBase(value: string) {
    setApiBaseUrl(value);
  }

  /**
   * Single sign-on handoff from the host page. The host has already
   * authenticated the user; it passes that identity down so the widget never
   * shows its own login. Set via `user` / `secret` attributes on the element.
   */
  @Input() user?: string;
  @Input() secret?: string;

  ngOnInit(): void {
    // The custom element is created lazily on connect, so the router-outlet does
    // not exist when the app boots. The widget build uses withDisabledInitialNavigation()
    // so we control when the first navigation runs — here we first resolve the host
    // SSO handoff, THEN show the chat. The widget has no login screen of its own.
    if (this.auth.isAuthenticated() || !this.user) {
      this.startRouting();
      return;
    }

    this.connecting.set(true);
    this.auth.login({ username: this.user, password: this.secret ?? '' }).subscribe({
      next: () => {
        this.connecting.set(false);
        this.startRouting();
      },
      error: () => {
        this.connecting.set(false);
        this.startRouting();
      }
    });
  }

  private startRouting(): void {
    if (!this.router.navigated) {
      void this.router.initialNavigation();
    }
  }

  toggle(): void {
    this.open.update((o) => !o);
  }

  close(): void {
    this.open.set(false);
  }
}
