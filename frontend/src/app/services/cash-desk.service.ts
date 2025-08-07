import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CashDesk } from '../models/cash-desk.model';

@Injectable({
  providedIn: 'root'
})
export class CashDeskService {
  private readonly apiUrl = '/api/cashdesks';

  constructor(private http: HttpClient) {}

  getCashDesks(): Observable<CashDesk[]> {
    return this.http.get<CashDesk[]>(this.apiUrl);
  }
}