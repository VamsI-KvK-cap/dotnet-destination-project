import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { LoggingService } from '../../services/logging.service';

@Component({
  selector: 'app-cash-adjustment-form',
  templateUrl: './cash-adjustment-form.component.html',
  styleUrls: ['./cash-adjustment-form.component.css']
})
export class CashAdjustmentFormComponent implements OnInit {
  cashAdjustmentForm: FormGroup;
  isFormVisible: boolean = false;

  constructor(private fb: FormBuilder, private loggingService: LoggingService) {
    this.cashAdjustmentForm = this.fb.group({
      amount: [''],
      reason: ['']
    });
  }

  ngOnInit(): void {}

  showForm(): void {
    this.isFormVisible = true;
    this.triggerLogging();
  }

  triggerLogging(): void {
    this.loggingService.log('Cash adjustment form displayed').subscribe({
      next: () => {},
      error: (err) => {
        console.error('Logging API error:', err);
      }
    });
  }
}