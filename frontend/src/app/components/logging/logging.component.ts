import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { LoggingService } from '../../services/logging.service';

@Component({
  selector: 'app-logging',
  templateUrl: './logging.component.html',
  styleUrls: ['./logging.component.css']
})
export class LoggingComponent {
  loggingForm: FormGroup;
  message: string = '';

  constructor(private fb: FormBuilder, private loggingService: LoggingService) {
    this.loggingForm = this.fb.group({
      actionType: ['', Validators.required],
      userId: ['', Validators.required],
      details: ['', Validators.required]
    });
  }

  logAction(): void {
    if (this.loggingForm.valid) {
      const logData = this.loggingForm.value;

      this.loggingService.logAction(logData).subscribe({
        next: () => {
          this.message = 'Action logged successfully.';
        },
        error: () => {
          this.message = 'Failed to log action. Please try again.';
        }
      });
    } else {
      this.message = 'Please fill in all required fields.';
    }
  }
}