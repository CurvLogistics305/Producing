import { Component, ElementRef, HostListener } from '@angular/core';
import { Router } from '@angular/router';
import { NgIf } from '@angular/common';

@Component({
  selector: 'app-quick-create-nav',
  standalone: true,
  imports: [NgIf],
  templateUrl: './quick-create-nav.component.html',
  styleUrl: './quick-create-nav.component.css'
})
export class QuickCreateNavComponent {
  isOpen = false;

  constructor(private router: Router, private el: ElementRef) {}

  toggle() {
    this.isOpen = !this.isOpen;
  }

  navigate(path: string) {
    this.isOpen = false;
    this.router.navigate([path]);
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    if (!this.el.nativeElement.contains(event.target)) {
      this.isOpen = false;
    }
  }
}
