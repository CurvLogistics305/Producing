import { Component, OnInit } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from 'src/services/auth/auth.service';

const PUBLIC_ROUTES = ['/login', '/forgot-password', '/reset-password'];

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css'],
  standalone: true,
  imports: [
    RouterModule
  ]
})
export class AppComponent implements OnInit {
  title = 'ProducingClient';

  constructor(private authService: AuthService, private router: Router) { }

  ngOnInit() {
    if (PUBLIC_ROUTES.some(route => window.location.pathname.startsWith(route))) return;

    this.authService.tryRestoreSession().subscribe((restored) => {
      if (!restored) {
        this.authService.logout();
      }
    });
  }
}
