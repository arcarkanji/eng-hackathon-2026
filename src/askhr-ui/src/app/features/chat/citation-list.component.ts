import { Component, Input } from '@angular/core';
import { Citation } from '../../core/models/chat.models';

@Component({
  selector: 'app-citation-list',
  standalone: true,
  template: `
    @if (citations.length > 0) {
      <div class="sources">
        <div class="sources-head">
          <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.8">
            <path d="M7 8h10M7 12h10M7 16h6" />
            <rect x="3.5" y="3.5" width="17" height="17" rx="3" />
          </svg>
          <span>Sources &amp; references</span>
        </div>

        <div class="chips">
          @for (citation of citations; track citation.chunkId) {
            @if (citation.sharePointUrl) {
              <a
                class="source-chip"
                [href]="citation.sharePointUrl"
                target="_blank"
                rel="noopener noreferrer"
              >
                <svg class="doc" viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.7">
                  <path d="M14 3H7a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h10a2 2 0 0 0 2-2V8l-5-5z" />
                  <path d="M14 3v5h5" />
                </svg>
                <span class="file">{{ citation.fileName }}</span>
                @if (citation.pageNumber) {
                  <span class="page">p.{{ citation.pageNumber }}</span>
                }
                <svg class="ext" viewBox="0 0 24 24" width="12" height="12" fill="none" stroke="currentColor" stroke-width="1.8">
                  <path d="M7 17L17 7M9 7h8v8" />
                </svg>
              </a>
            } @else {
              <span class="source-chip static">
                <svg class="doc" viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.7">
                  <path d="M14 3H7a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h10a2 2 0 0 0 2-2V8l-5-5z" />
                  <path d="M14 3v5h5" />
                </svg>
                <span class="file">{{ citation.fileName }}</span>
                @if (citation.pageNumber) {
                  <span class="page">p.{{ citation.pageNumber }}</span>
                }
              </span>
            }
          }
        </div>
      </div>
    }
  `,
  styles: `
    .sources {
      margin-top: 0.85rem;
      padding-top: 0.8rem;
      border-top: 1px dashed var(--border-strong);
    }

    .sources-head {
      display: flex;
      align-items: center;
      gap: 0.4rem;
      margin-bottom: 0.55rem;
      color: var(--text-subtle);
      font-size: 0.72rem;
      font-weight: 600;
      text-transform: uppercase;
      letter-spacing: 0.05em;
    }

    .chips {
      display: flex;
      flex-wrap: wrap;
      gap: 0.45rem;
    }

    .source-chip {
      display: inline-flex;
      align-items: center;
      gap: 0.4rem;
      max-width: 100%;
      padding: 0.38rem 0.7rem;
      border-radius: var(--radius-pill);
      border: 1px solid var(--border-strong);
      background: var(--surface-muted);
      color: var(--primary-strong);
      font-size: 0.8rem;
      font-weight: 500;
      text-decoration: none;
      transition: transform 0.12s ease, border-color 0.15s ease, background 0.15s ease, box-shadow 0.15s ease;
    }

    a.source-chip:hover {
      transform: translateY(-1px);
      border-color: var(--primary);
      background: var(--primary-soft);
      box-shadow: var(--shadow-xs);
    }

    .source-chip.static {
      color: var(--text-muted);
      cursor: default;
    }

    .source-chip .doc {
      flex: none;
      color: var(--primary);
    }

    .source-chip.static .doc {
      color: var(--text-subtle);
    }

    .source-chip .file {
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
      max-width: 16rem;
    }

    .source-chip .page {
      flex: none;
      padding: 0.05rem 0.4rem;
      border-radius: var(--radius-pill);
      background: var(--surface-sunken);
      color: var(--text-muted);
      font-size: 0.7rem;
      font-weight: 600;
    }

    .source-chip .ext {
      flex: none;
      opacity: 0.6;
    }
  `
})
export class CitationListComponent {
  @Input({ required: true }) citations: Citation[] = [];
}
