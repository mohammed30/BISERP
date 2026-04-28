import { Component, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-cost-centers',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './cost-centers.html',
  styleUrl: './cost-centers.css'
})
export class CostCenters implements OnInit {
  private http = inject(HttpClient);
  centers = signal<any[]>([]);

  ngOnInit() {
    this.loadCenters();
  }

  loadCenters() {
    this.http.get<any>('https://localhost:7165/api/finance/cost-centers').subscribe(res => {
      if (res.succeeded) {
        this.centers.set(res.data);
      }
    });
  }
}
