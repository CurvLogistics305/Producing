import { Component, Inject, OnInit } from '@angular/core';
import { PreloadImagesService } from '../../../services/preload-images.service';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from 'src/services/auth/auth.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css'],
  standalone: true,
  imports: [FormsModule, CommonModule, RouterModule]
})
export class LoginComponent implements OnInit {
  currentTime: string | undefined;
  currentDate: string | undefined;
  backgroundImages: string[] = [
    '../../assets/bg-images/login-bg1.webp',
    '../../assets/bg-images/login-bg2.webp',
    '../../assets/bg-images/login-bg3.webp',
    '../../assets/bg-images/login-bg4.webp',
    '../../assets/bg-images/login-bg5.webp',
    '../../assets/bg-images/login-bg6.webp',
    '../../assets/bg-images/login-bg10.webp'
  ];
  backgroundImage: string | undefined;

  email: string = '';
  password: string = '';
  errorMessage: string = '';

  constructor(
    @Inject(PreloadImagesService) private preloadImagesService: PreloadImagesService,
    private authService: AuthService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.preloadImagesService.preload(this.backgroundImages);
    this.updateTime();
    this.setRandomBackground();
  }

  updateTime(): void {
    const now = new Date();
    this.currentTime = now.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
    this.currentDate = now.toLocaleDateString([], { year: 'numeric', month: 'long', day: 'numeric' });
  }

  setRandomBackground(): void {
    const randomIndex = Math.floor(Math.random() * this.backgroundImages.length);
    this.backgroundImage = this.backgroundImages[randomIndex];
  }

  onSubmit(): void {
    this.errorMessage = '';
    this.authService.login(this.email, this.password).subscribe(
      () => {
        this.router.navigate(['/home']);
      },
      (error: any) => {
        console.error('Login failed', error);
        if (error?.status === 401) {
          this.errorMessage = 'Incorrect email or password.';
        } else {
          this.errorMessage = 'Something went wrong. Please try again.';
        }
      }
    );
  }
}