package models;

import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface AdjustmentType {
  adjustmentTypeId: string;
  name: string;
}

export interface AffectationType {
  affectationType: string;
}

export interface CashDesk {
  cashDeskId: string;
}

export interface SlotMachine {
  slotId: string;
}

export interface Terminal {
  terminalId: string;
}

export interface CashAdjustmentRequest {
  adjustmentTypeId: string;
  cashDeskId: string;
  terminalId: string;
  slotMachineId: string;
  userInput: string;
  amount: number;
  timestamp: string;
}

export interface CashAdjustmentResponse {
  success: boolean;
  message: string;
  data: {
    adjustmentId: string;
    adjustmentType: AdjustmentType;
    cashDesk: CashDesk;
    terminal: Terminal;
    slotMachine: SlotMachine;
    amount: number;
    timestamp: string;
  };
}

export interface ValidationResult {
  isValid: boolean;
  errors: string[];
}

@Injectable({
  providedIn: 'root',
})
export class CashAdjustmentService {
  private readonly apiUrl = '/api/cash-adjustments';

  constructor(private http: HttpClient) {}

  createCashAdjustment(request: CashAdjustmentRequest): Observable<CashAdjustmentResponse> {
    return this.http.post<CashAdjustmentResponse>(`${this.apiUrl}/create`, request);
  }

  validateCashAdjustment(request: CashAdjustmentRequest): Observable<ValidationResult> {
    return this.http.post<ValidationResult>(`${this.apiUrl}/validate`, request);
  }
}