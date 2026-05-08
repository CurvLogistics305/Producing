import { NgForOf, NgIf } from '@angular/common';
import { Component, Input, OnChanges, OnInit, TemplateRef, ViewChild } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTooltipModule } from '@angular/material/tooltip';

@Component({
  standalone: true,
  imports: [
    NgForOf,
    NgIf,
    MatSnackBarModule,
    MatTooltipModule
  ],
  selector: 'app-sidebar-menu-item',
  templateUrl: './sidebar-menu-item.component.html',
  styleUrls: ['./sidebar-menu-item.component.css'],
})
export class SidebarMenuItemComponent implements OnInit, OnChanges {
  @Input() item: any;
  @Input() collapsed = false;

  isOpen = false;
  isActive = false;
  isChildActive = false;

  constructor(
    private router: Router,
    private snackBar: MatSnackBar
  ) {
    // React to route changes
    this.router.events.subscribe(() => {
      this.evaluateRouteState();
    });
  }

  ngOnInit() {
    this.evaluateRouteState();
  }

  ngOnChanges() {
    if (!this.collapsed && this.item.submenu?.length) {
      this.isOpen = true;
    }

    if (this.collapsed) {
      this.isOpen = false;
    }
  }

  evaluateRouteState() {
    const current = this.router.url;

    // Direct match?
    this.isActive = this.item.link && current.startsWith(this.item.link);

    // Submenu match?
    this.isChildActive = this.item.submenu?.some((s: any) =>
      s.link && current.startsWith(s.link)
    );

    // Auto-open parent if a child is active
    if (this.isChildActive) {
      this.isOpen = true;
    }
  }

  getIconPath(name: string) {
    return `/assets/icons/${name}.svg`;
  }

  toggle() {
    if (this.item.comingSoon) {
      this.showComingSoon();
      return;
    }

    if (this.item.submenu?.length > 0) {
      this.isOpen = !this.isOpen;
    } else if (this.item.link) {
      this.router.navigate([this.item.link]);
    }
  }

  navigate(sub: any) {
    if (sub.comingSoon) {
      this.showComingSoon();
      return;
    }
    this.router.navigate([sub.link]);
  }

  toggleSubmenu(event: MouseEvent) {
    event.stopPropagation(); // prevent interfering
    this.isOpen = !this.isOpen;
  }

  navigateParent(event: MouseEvent) {
    event.stopPropagation();

    if (this.item.comingSoon) {
      this.showComingSoon();
      return;
    }

    if (this.item.link) {
      this.router.navigate([this.item.link]);
    }

    if (this.item.submenu?.length) {
      this.isOpen = true;
    }
  }

  isSubActive(link: string): boolean {
    return this.router.url.startsWith(link);
  }

  private showComingSoon() {
    this.snackBar.open('🚧 This feature is coming soon!', 'OK', {
      duration: 2500,
      horizontalPosition: 'center',
      verticalPosition: 'bottom'
    });
  }
}