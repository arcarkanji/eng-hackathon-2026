import { Component, inject } from '@angular/core';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-chat',
  standalone: true,
  template: `
    <div class="chat-shell">
      <header>
        <div>
          <h1>AskHR</h1>
          <p>Welcome, {{ session?.displayName }}</p>
        </div>
        <button type="button" (click)="logout()">Sign out</button>
      </header>
      <main>
        <p>Chat interface will be implemented in the next task.</p>
      </main>
    </div>
  `,
  styles: `
    .chat-shell {
      min-height: 100vh;
      display: grid;
      grid-template-rows: auto 1fr;
    }
    header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 1rem 1.5rem;
      border-bottom: 1px solid #e5e7eb;
    }
    main {
      padding: 1.5rem;
    }
    button {
      border: 0;
      border-radius: 8px;
      padding: 0.5rem 0.75rem;
      background: #eef2f7;
      cursor: pointer;
    }
  `
})
export class ChatComponent {
  private readonly auth = inject(AuthService);
  readonly session = this.auth.getSession();

  logout(): void {
    this.auth.logout();
  }
}
