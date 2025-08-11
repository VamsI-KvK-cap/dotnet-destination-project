import { Component, OnInit } from '@angular/core';
import { TerminalService } from '../../services/terminal.service';
import { Terminal } from '../../models/terminal.model';
import { catchError } from 'rxjs/operators';
import { of } from 'rxjs';

@Component({
  selector: 'app-terminal',
  templateUrl: './terminal.component.html',
  styleUrls: ['./terminal.component.css']
})
export class TerminalComponent implements OnInit {
  terminals: Terminal[] = [];
  selectedCashDeskId: number = 0;
  isLoading: boolean = false;
  errorMessage: string = '';

  constructor(private terminalService: TerminalService) {}

  ngOnInit(): void {
    this.fetchTerminals();
  }

  fetchTerminals(): void {
    if (this.selectedCashDeskId <= 0) {
      this.errorMessage = 'Invalid Cash Desk ID.';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';

    this.terminalService.getTerminalsByCashDeskId(this.selectedCashDeskId)
      .pipe(
        catchError((error) => {
          this.errorMessage = 'Failed to fetch terminal data.';
          this.isLoading = false;
          return of([]);
        })
      )
      .subscribe((data: Terminal[]) => {
        this.terminals = data;
        this.isLoading = false;
      });
  }
}