import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';

@Component({
  selector: 'app-post-status-confirm',
  standalone: true,
  imports: [CommonModule, MatDialogModule],
  templateUrl: './post-status-confirm.component.html',
  styleUrl: './post-status-confirm.component.css'
})
export class PostStatusConfirmComponent {
  constructor(private dialogRef: MatDialogRef<PostStatusConfirmComponent>) {}

  confirm(): void {
    this.dialogRef.close(true);
  }

  cancel(): void {
    this.dialogRef.close(false);
  }
}
