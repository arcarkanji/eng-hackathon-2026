import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../core/services/auth.service';
import { AskService } from '../../core/services/ask.service';
import { ChatMessage } from '../../core/models/chat.models';
import { MessageBubbleComponent } from './message-bubble.component';

@Component({
  selector: 'app-chat',
  standalone: true,
  imports: [ReactiveFormsModule, MessageBubbleComponent],
  templateUrl: './chat.component.html',
  styleUrl: './chat.component.scss'
})
export class ChatComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly askService = inject(AskService);

  readonly session = this.auth.getSession();
  readonly messages = signal<ChatMessage[]>([]);
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);

  readonly form = this.fb.nonNullable.group({
    question: ['', [Validators.required, Validators.maxLength(2000)]]
  });

  submit(): void {
    if (this.form.invalid || this.loading()) {
      this.form.markAllAsTouched();
      return;
    }

    const question = this.form.getRawValue().question.trim();
    this.messages.update((items) => [
      ...items,
      { id: crypto.randomUUID(), role: 'user', content: question }
    ]);
    this.form.reset();
    this.loading.set(true);
    this.error.set(null);

    this.askService.ask({ question }).subscribe({
      next: (response) => {
        const isUnsupported = response.answer === 'There is no available data for this language.';
        this.messages.update((items) => [
          ...items,
          {
            id: crypto.randomUUID(),
            role: 'assistant',
            content: response.answer,
            detectedLanguage: response.detectedLanguage,
            country: response.country,
            citations: response.citations,
            isError: isUnsupported
          }
        ]);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Unable to get an answer right now. Please try again.');
        this.loading.set(false);
      }
    });
  }

  onTranslated(updated: ChatMessage): void {
    this.messages.update((items) =>
      items.map((item) => (item.id === updated.id ? updated : item))
    );
  }

  logout(): void {
    this.auth.logout();
  }
}
