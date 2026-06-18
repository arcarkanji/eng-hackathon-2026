import { Component, ElementRef, effect, inject, signal, viewChild } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../core/services/auth.service';
import { AskService } from '../../core/services/ask.service';
import { ChatMessage } from '../../core/models/chat.models';
import { MessageBubbleComponent } from './message-bubble.component';

interface LanguageOption {
  code: 'auto' | 'en' | 'sr' | 'sq';
  label: string;
  short: string;
}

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

  readonly languages: LanguageOption[] = [
    { code: 'auto', label: 'Auto-detect', short: 'Auto' },
    { code: 'en', label: 'English', short: 'EN' },
    { code: 'sr', label: 'Serbian', short: 'SR' },
    { code: 'sq', label: 'Albanian', short: 'SQ' }
  ];
  readonly language = signal<LanguageOption>(this.languages[0]);
  readonly langOpen = signal(false);

  readonly suggestions = [
    'How many vacation days am I entitled to?',
    'What is the parental leave policy?',
    'How do I submit an expense report?',
    'What are the working hours and remote work rules?'
  ];

  private readonly scrollAnchor = viewChild<ElementRef<HTMLDivElement>>('scrollAnchor');

  readonly form = this.fb.nonNullable.group({
    question: ['', [Validators.required, Validators.maxLength(2000)]]
  });

  constructor() {
    effect(() => {
      // Re-run whenever the conversation or loading state changes, then scroll to newest.
      this.messages();
      this.loading();
      queueMicrotask(() =>
        this.scrollAnchor()?.nativeElement.scrollIntoView({ behavior: 'smooth', block: 'end' })
      );
    });
  }

  toggleLang(): void {
    this.langOpen.update((open) => !open);
  }

  closeLang(): void {
    this.langOpen.set(false);
  }

  selectLanguage(option: LanguageOption): void {
    this.language.set(option);
    this.langOpen.set(false);
  }

  useSuggestion(text: string): void {
    this.form.setValue({ question: text });
    this.submit();
  }

  onKeydown(event: KeyboardEvent): void {
    if (event.key === 'Enter' && !event.shiftKey) {
      event.preventDefault();
      this.submit();
    }
  }

  submit(): void {
    if (this.form.invalid || this.loading()) {
      this.form.markAllAsTouched();
      return;
    }

    const question = this.form.getRawValue().question.trim();
    if (!question) {
      return;
    }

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
        const message: ChatMessage = {
          id: crypto.randomUUID(),
          role: 'assistant',
          content: response.answer,
          detectedLanguage: response.detectedLanguage,
          country: response.country,
          citations: response.citations,
          isError: isUnsupported
        };
        this.messages.update((items) => [...items, message]);
        this.loading.set(false);
        this.applyGlobalLanguage(message);
      },
      error: () => {
        this.error.set('Unable to get an answer right now. Please try again.');
        this.loading.set(false);
      }
    });
  }

  private applyGlobalLanguage(message: ChatMessage): void {
    const target = this.language();
    if (target.code === 'auto' || message.isError || !message.content) {
      return;
    }
    if (message.detectedLanguage?.toLowerCase() === target.code) {
      return;
    }

    this.askService.translate({ text: message.content, targetLanguage: target.code }).subscribe({
      next: (res) => {
        this.messages.update((items) =>
          items.map((m) =>
            m.id === message.id
              ? { ...m, translatedContent: res.translatedText, translatedLanguage: res.targetLanguage }
              : m
          )
        );
      },
      error: () => {
        /* keep the original answer if translation fails */
      }
    });
  }

  logout(): void {
    this.auth.logout();
  }
}
