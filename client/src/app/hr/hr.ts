import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-hr',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="module-container">
      <div class="module-header">
        <h1>الموارد البشرية</h1>
        <button class="btn btn-primary">إضافة موظف</button>
      </div>
      <div class="stats-row">
        <div class="stat-box">عدد الموظفين: 45</div>
        <div class="stat-box">طلبات الإجازة: 3</div>
      </div>
    </div>
  `,
  styles: [`
    .module-container { padding: 2rem; color: var(--text-main); }
    .module-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 2rem; }
    .stats-row { display: grid; grid-template-columns: 1fr 1fr; gap: 1rem; }
    .stat-box { background: var(--surface); padding: 1.5rem; border-radius: 1rem; border: 1px solid var(--border); box-shadow: var(--shadow); font-weight: bold; }
  `]
})
export class HR {}
