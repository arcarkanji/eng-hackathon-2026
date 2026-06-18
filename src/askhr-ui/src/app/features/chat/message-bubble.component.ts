import { UpperCasePipe } from '@angular/common';
import { Component, Input } from '@angular/core';
import { ChatMessage } from '../../core/models/chat.models';
import { CitationListComponent } from './citation-list.component';

@Component({
  selector: 'app-message-bubble',
  standalone: true,
  imports: [CitationListComponent, UpperCasePipe],
  templateUrl: './message-bubble.component.html',
  styleUrl: './message-bubble.component.scss'
})
export class MessageBubbleComponent {
  @Input({ required: true }) message!: ChatMessage;
}
