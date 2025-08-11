import { Component, OnInit } from '@angular/core';
import { CashDeskService } from '../../services/cash-desk.service';
import { CashDesk } from '../../models/cash-desk.model';

@Component({
  selector: 'app-cash-desk-combo-box',
  template: `
    <label for="cashDesk">Select Cash Desk:</label>
    <select id="cashDesk" [(ngModel)]="selectedCashDesk" (change)="onCashDeskChange($event.target.value)">
      <option *ngFor="let cashDesk of cashDesks" [value]="cashDesk.id">
        {{ cashDesk.name }}
      </option>
    </select>
  `,
  styleUrls: ['./cash-desk-combo-box.component.css']
})
export class CashDeskComboBoxComponent implements OnInit {
  cashDesks: CashDesk[] = [];
  selectedCashDesk: string = '';

  constructor(private cashDeskService: CashDeskService) {}

  ngOnInit(): void {
    this.cashDeskService.getCashDesks().subscribe({
      next: (data: CashDesk[]) => {
        this.cashDesks = data;
      },
      error: (err) => {
        console.error('Error fetching cash desks:', err);
      }
    });
  }

  onCashDeskChange(selectedId: string): void {
    this.selectedCashDesk = selectedId;
    console.log('Selected Cash Desk ID:', this.selectedCashDesk);
  }
}