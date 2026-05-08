import { Component, ElementRef, Input, ViewChild } from '@angular/core';
import { SidebarLogoComponent } from './sidebar-logo/sidebar-logo.component';
import { SidebarMenuComponent } from './sidebar-menu/sidebar-menu.component';

@Component({
  standalone: true,
  imports: [SidebarLogoComponent, SidebarMenuComponent],
  selector: 'app-sidebar',
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.css',
})
export class SidebarComponent  {
  @ViewChild('sidebarRef') sidebarRef!: ElementRef;

  isPinnedOpen = false;
  isHovering = false;

  constructor(private elementRef: ElementRef) { }

  get isCollapsed(): boolean {
    return !this.isPinnedOpen && !this.isHovering;
  }

  onMouseEnter() {
    if (!this.isPinnedOpen) {
      this.isHovering = true;
    }
  }

  onMouseLeave() {
    if (!this.isPinnedOpen) {
      this.isHovering = false;
    }
  }

  toggleSidebar() {
    this.isPinnedOpen = !this.isPinnedOpen;
    if (!this.isPinnedOpen) {
      this.isHovering = false;
    }
  }
}