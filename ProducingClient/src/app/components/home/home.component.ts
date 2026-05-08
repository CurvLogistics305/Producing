import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { UserService } from 'src/services/shared/user.service';
import { ContentAreaComponent } from '../content-area/content-area.component';

@Component({
  standalone: true,
  imports: [ContentAreaComponent],
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css'],
})
export class HomeComponent {}
