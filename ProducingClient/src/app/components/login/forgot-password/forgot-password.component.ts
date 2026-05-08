import { NgIf } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from 'src/services/auth/auth.service';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-forgot-password',
  templateUrl: './forgot-password.component.html',
  styleUrls: ['./forgot-password.component.css'],
  standalone: true,
  imports: [
    FormsModule,
    NgIf
  ]
})
export class ForgotPasswordComponent {
  email: string = '';

  success = false;

  constructor(
    private authService: AuthService,
    private router: Router,
    private toastr: ToastrService
  ) { }

  onSubmit(): void {
    this.authService.forgotPassword(this.email).subscribe(
      () => {
        this.success = true;
      },
      (error) => {
        console.error('Error sending reset password link', error);
        this.toastr.error('Failed to send reset password link. Please try again.');
      }
    );
  }

  backToLogin() {
    this.router.navigate(['/login']);
  }
}
