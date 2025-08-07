import { Component } from '@angular/core';
import { ResourceCleanupService } from './resource-cleanup.service';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-resource-cleanup',
  template: `
    <div class="resource-cleanup-container">
      <button mat-raised-button color="primary" (click)="triggerCleanup()" [disabled]="isLoading">
        {{ isLoading ? 'Cleaning...' : 'Cleanup Resources' }}
      </button>
      <div *ngIf="message" class="result-message" [ngClass]="{ 'success': isSuccess, 'error': !isSuccess }">
        {{ message }}
      </div>
    </div>
  `,
  styles: [`
    .resource-cleanup-container {
      display: flex;
      flex-direction: column;
      justify-content: center;
      align-items: center;
      height: 100%;
    }
    button {
      margin-top: 20px;
    }
    .result-message {
      margin-top: 20px;
      font-size: 16px;
    }
    .success {
      color: green;
    }
    .error {
      color: red;
    }
  `]
})
export class ResourceCleanupComponent {
  isLoading = false;
  message: string | null = null;
  isSuccess = false;

  constructor(
    private resourceCleanupService: ResourceCleanupService,
    private snackBar: MatSnackBar
  ) {}

  triggerCleanup(): void {
    this.isLoading = true;
    this.message = null;

    this.resourceCleanupService.cleanupResources().subscribe({
      next: () => {
        this.isLoading = false;
        this.isSuccess = true;
        this.message = 'Resources cleaned up successfully!';
        this.snackBar.open(this.message, 'Close', { duration: 3000 });
      },
      error: () => {
        this.isLoading = false;
        this.isSuccess = false;
        this.message = 'Failed to clean up resources. Please try again.';
        this.snackBar.open(this.message, 'Close', { duration: 3000 });
      }
    });
  }
}