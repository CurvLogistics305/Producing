import { Component } from '@angular/core';
import { MatDialogRef } from '@angular/material/dialog';

@Component({
  selector: 'app-delete-confirmation',
  //standalone: true,
  //imports: [],
  templateUrl: './delete-confirmation.component.html',
  styleUrl: './delete-confirmation.component.css'
})
export class DeleteConfirmationComponent {
  constructor(private dialogRef: MatDialogRef<DeleteConfirmationComponent>) { }

  confirmDelete(): void {
    this.dialogRef.close(true); // Pass `true` if the user confirms
  }

  closeModal(): void {
    this.dialogRef.close(false); // Pass `false` if the user cancels
  }
}
