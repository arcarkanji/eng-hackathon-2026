import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AskRequest,
  AskResponse,
  TranslateAnswerRequest,
  TranslateAnswerResponse
} from '../models/chat.models';

@Injectable({ providedIn: 'root' })
export class AskService {
  private readonly http = inject(HttpClient);

  ask(request: AskRequest): Observable<AskResponse> {
    return this.http.post<AskResponse>(`${environment.apiBaseUrl}/ask`, request);
  }

  translate(request: TranslateAnswerRequest): Observable<TranslateAnswerResponse> {
    return this.http.post<TranslateAnswerResponse>(`${environment.apiBaseUrl}/answers/translate`, request);
  }
}
