import { Component } from '@angular/core';
import { UserInputValidationService } from '../../services/user-input-validation.service';

@Component({
  selector: 'app-user-input-validation',
  templateUrl: './user-input-validation.component.html',
  styleUrls: ['./user-input-validation.component.css']
})
export class UserInputValidationComponent {
  cashDeskId: string = '';
  slotMachineId: string = '';
  validationMessage: string = '';
  isError: boolean = false;

  constructor(private userInputValidationService: UserInputValidationService) {}

  validateInputs(): void {
    this.userInputValidationService.validateInputs(this.cashDeskId, this.slotMachineId)
      .subscribe(
        response => {
          this.isError = false;
          this.validationMessage = response.message;
        },
        error => {
          this.isError = true;
          this.validationMessage = error.message || 'An error occurred during validation.';
        }
      );
  }
}