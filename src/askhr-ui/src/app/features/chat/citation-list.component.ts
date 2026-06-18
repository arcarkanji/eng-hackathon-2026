import { Component, Input } from '@angular/core';
import { Citation } from '../../core/models/chat.models';

@Component({
  selector: 'app-citation-list',
  standalone: true,
  template: `
    @if (citations.length > 0) {
      <div class="citations">
        <h3>Sources</h3>
        <ul>
          @for (citation of citations; track citation.chunkId) {
            <li>
              @if (citation.sharePointUrl) {
                <a [href]="citation.sharePointUrl" target="_blank" rel="noopener noreferrer">
                  {{ citation.fileName }}
                </a>
              } @else {
                <span>{{ citation.fileName }}</span>
              }
              @if (citation.pageNumber) {
                <span class="page">(p. {{ citation.pageNumber }})</span>
              }
            </li>
          }
        </ul>
      </div>
    }
  `,
  styles: `
    .citations {
      margin-top: 0.75rem;
      padding-top: 0.75rem;
      border-top: 1px solid #e5e7eb;
    }
    h3 {
      margin: 0 0 0.5rem;
      font-size: 0.85rem;
      color: #5b6670;
    }
    ul {
      margin: 0;
      padding-left: 1.1rem;
    }
    li {
      margin-bottom: 0.25rem;
      font-size: 0.9rem;
    }
    a {
      color: #0b5fff;
      text-decoration: none;
    }
    .page {
      color: #6b7280;
      margin-left: 0.25rem;
    }
  `
})
export class CitationListComponent {
  @Input({ required: true }) citations: Citation[] = [];
}
