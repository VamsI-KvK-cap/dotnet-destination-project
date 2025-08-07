package frontend.src.app.services;

import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class UserInputValidationService {
  private readonly apiUrl = '/api/validate-user-input';

  constructor(private http: HttpClient) {}

  validateUserInput(cashDeskId: number, slotMachineId: number): Observable<any> {
    const payload = { cashDeskId, slotMachineId };
    return this.http.post<any>(this.apiUrl, payload).pipe(
      catchError(error => throwError(() => error))
    );
  }
}