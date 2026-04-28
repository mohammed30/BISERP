import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './users.html',
  styleUrl: './users.css',
})
export class Users {
  users = signal([
    { id: 1, name: 'محمد أحمد', email: 'admin@biserp.com', role: 'مدير النظام', status: 'نشط' },
    { id: 2, name: 'أحمد علي', email: 'accountant@biserp.com', role: 'محاسب', status: 'نشط' },
    { id: 3, name: 'سارة حسن', email: 'hr@biserp.com', role: 'موارد بشرية', status: 'غير نشط' },
  ]);

  roles = signal(['مدير النظام', 'محاسب', 'أمين مخزن', 'موارد بشرية']);
}
