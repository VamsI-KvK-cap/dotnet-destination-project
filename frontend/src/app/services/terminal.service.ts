import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

export interface Terminal {
  id: number;
  name: string;
  status: string;
}

@Injectable({
  providedIn: 'root'
})
export class TerminalService {
  private readonly apiUrl = '/api/terminals';

  constructor(private http: HttpClient) {}

  getTerminalsByCashDeskId(cashDeskId: number): Observable<Terminal[]> {
    return this.http.get<Terminal[]>(`${this.apiUrl}?cashDeskId=${cashDeskId}`).pipe(
      catchError(error => throwError(() => error))
    );
  }
}