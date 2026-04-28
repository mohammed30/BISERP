import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule, RouterOutlet],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class Dashboard {
  private router = inject(Router);
  
  expandedMenus = signal<Record<string, boolean>>({
    finance: true
  });

  toggleMenu(menu: string) {
    this.expandedMenus.update(prev => ({
      ...prev,
      [menu]: !prev[menu]
    }));
  }

  userName = signal('المدير العام');

  goTo(path: string) {
    console.log('Navigating to:', path);
    this.router.navigate([path]);
  }

  isDarkMode = signal(false);

  toggleDarkMode() {
    this.isDarkMode.set(!this.isDarkMode());
    if (this.isDarkMode()) {
      document.body.classList.add('dark');
    } else {
      document.body.classList.remove('dark');
    }
  }

  logout() {
    console.log('Logout called!');
    localStorage.removeItem('token');
    this.router.navigate(['/login']);
  }
}
