package app.models;

import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class ValidationRequest {
  cashDeskId?: string | null;
  slotMachineId?: string | null;
  transactionType?: string | null;

  constructor(
    private http: HttpClient,
    cashDeskId?: string | null,
    slotMachineId?: string | null,
    transactionType?: string | null
  ) {
    this.cashDeskId = cashDeskId;
    this.slotMachineId = slotMachineId;
    this.transactionType = transactionType;
  }

  validateRequest(): Promise<any> {
    const payload = {
      cashDeskId: this.cashDeskId,
      slotMachineId: this.slotMachineId,
      transactionType: this.transactionType
    };

    return this.http.post('/api/validate-request', payload).toPromise();
  }
}