import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, tap } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class CashAdjustmentService {
  private readonly baseUrl = '/api/cash-adjustment';

  constructor(private http: HttpClient) {}

  activateDialog(): Observable<any> {
    return this.http.post(`${this.baseUrl}/activate-dialog`, {}).pipe(
      tap(() => this.logEvent('Dialog activated')),
      catchError(this.handleError)
    );
  }

  closeDialog(): Observable<any> {
    return this.http.post(`${this.baseUrl}/close-dialog`, {}).pipe(
      tap(() => this.logEvent('Dialog closed')),
      catchError(this.handleError)
    );
  }

  fetchAdjustmentTypes(): Observable<any> {
    return this.http.get(`${this.baseUrl}/adjustment-types`).pipe(
      tap(() => this.logEvent('Fetched adjustment types')),
      catchError(this.handleError)
    );
  }

  fetchCashDesks(): Observable<any> {
    return this.http.get(`${this.baseUrl}/cash-desks`).pipe(
      tap(() => this.logEvent('Fetched cash desks')),
      catchError(this.handleError)
    );
  }

  fetchTerminals(): Observable<any> {
    return this.http.get(`${this.baseUrl}/terminals`).pipe(
      tap(() => this.logEvent('Fetched terminals')),
      catchError(this.handleError)
    );
  }

  fetchSlots(): Observable<any> {
    return this.http.get(`${this.baseUrl}/slots`).pipe(
      tap(() => this.logEvent('Fetched slots')),
      catchError(this.handleError)
    );
  }

  validateInput(data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/validate`, data).pipe(
      tap(() => this.logEvent('Validated input')),
      catchError(this.handleError)
    );
  }

  confirmAdjustment(data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/confirm`, data).pipe(
      tap(() => this.logEvent('Adjustment confirmed')),
      catchError(this.handleError)
    );
  }

  cancelAdjustment(data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/cancel`, data).pipe(
      tap(() => this.logEvent('Adjustment canceled')),
      catchError(this.handleError)
    );
  }

  triggerCleanup(): Observable<any> {
    return this.http.post(`${this.baseUrl}/cleanup`, {}).pipe(
      tap(() => this.logEvent('Cleanup triggered')),
      catchError(this.handleError)
    );
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    this.logError(error.message || 'Server Error');
    return throwError(error.message || 'Server Error');
  }

  private logEvent(message: string): void {
    console.log(`Event: ${message}`);
  }

  private logError(message: string): void {
    console.error(`Error: ${message}`);
  }
}