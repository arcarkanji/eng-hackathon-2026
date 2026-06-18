import { UpperCasePipe } from '@angular/common';
import { Component, EventEmitter, Input, Output, inject } from '@angular/core';
import { ChatMessage } from '../../core/models/chat.models';
import { CitationListComponent } from './citation-list.component';
import { AskService } from '../../core/services/ask.service';

@Component({
  selector: 'app-message-bubble',
  standalone: true,
  imports: [CitationListComponent, UpperCasePipe],
  templateUrl: './message-bubble.component.html',
  styleUrl: './message-bubble.component.scss'
})
export class MessageBubbleComponent {
  private readonly askService = inject(AskService);

  @Input({ required: true }) message!: ChatMessage;
  @Output() translated = new EventEmitter<ChatMessage>();

  readonly languages = [
    { code: 'en', label: 'English' },
    { code: 'sr', label: 'Serbian' },
    { code: 'sq', label: 'Albanian' }
  ];

  translating = false;

  translateTo(languageCode: string): void {
    if (this.message.role !== 'assistant' || this.translating) {
      return;
    }

    this.translating = true;
    this.askService
      .translate({ text: this.message.content, targetLanguage: languageCode })
      .subscribe({
        next: (response) => {
          this.translated.emit({
            ...this.message,
            translatedContent: response.translatedText,
            translatedLanguage: response.targetLanguage
          });
          this.translating = false;
        },
        error: () => {
          this.translating = false;
        }
      });
  }
}
