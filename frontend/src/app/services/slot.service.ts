import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, retry } from 'rxjs/operators';
import { Slot } from '../models/slot.model';

@Injectable({
  providedIn: 'root'
})
export class SlotService {
  private readonly baseUrl = '/api';

  constructor(private http: HttpClient) {}

  getSlots(terminalId: string): Observable<Slot[]> {
    const url = `${this.baseUrl}/GetSlots?terminalId=${terminalId}`;
    return this.http.get<Slot[]>(url).pipe(
      retry(3),
      catchError(this.handleError)
    );
  }

  getSlotDetails(slotId: string): Observable<Slot[]> {
    const url = `${this.baseUrl}/Slot?slotId=${slotId}`;
    return this.http.get<Slot[]>(url).pipe(
      retry(3),
      catchError(this.handleError)
    );
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    console.error('An error occurred:', error.message);
    return throwError(() => new Error('Something went wrong; please try again later.'));
  }
}