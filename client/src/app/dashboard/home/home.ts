import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration, ChartData, ChartType } from 'chart.js';

@Component({
  selector: 'app-dashboard-home',
  standalone: true,
  imports: [CommonModule, BaseChartDirective],
  templateUrl: './home.html',
})
export class DashboardHome {
  userName = signal('المدير العام');
  
  stats = signal([
    { title: 'إجمالي المبيعات', value: '45,230 ر.س', icon: 'payments', trend: '+12%', color: '#3b82f6' },
    { title: 'المخزون المتوفر', value: '1,240 قطعة', icon: 'inventory', trend: '-5%', color: '#10b981' },
    { title: 'الطلبات الجديدة', value: '18 طلب', icon: 'shopping_cart', trend: '+25%', color: '#f59e0b' },
    { title: 'العملاء النشطين', value: '156 عميل', icon: 'groups', trend: '+3%', color: '#6366f1' },
  ]);

  // Sales Chart
  public lineChartData: ChartData<'line'> = {
    labels: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun'],
    datasets: [
      {
        data: [65, 59, 80, 81, 56, 55],
        label: 'المبيعات الشهرية',
        borderColor: '#2563eb',
        backgroundColor: 'rgba(37, 99, 235, 0.1)',
        fill: true,
        tension: 0.4
      }
    ]
  };

  public lineChartOptions: ChartConfiguration['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: { display: false }
    },
    scales: {
      y: { beginAtZero: true, grid: { color: 'rgba(255,255,255,0.05)' } },
      x: { grid: { display: false } }
    }
  };

  // Distribution Chart
  public pieChartData: ChartData<'pie'> = {
    labels: ['إلكترونيات', 'ملابس', 'أثاث'],
    datasets: [
      {
        data: [300, 500, 100],
        backgroundColor: ['#3b82f6', '#10b981', '#f59e0b']
      }
    ]
  };

  public pieChartOptions: ChartConfiguration['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: { position: 'bottom' }
    }
  };
}
