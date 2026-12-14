
import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';

import { DashboardService } from '../../../core/services/dashboard.service';
import { DashboardResponse } from '../../../models/dashboard';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule],
  template: `
    <h2>Welcome to Admin Dashboard</h2>
    <p>Manage categories and products from this portal.</p>

    @if (loading()) {
      <p>Loading dashboard...</p>
    }

    @if (error()) {
      <p class="error">{{ error() }}</p>
      <button (click)="loadDashboard()">Retry</button>
    }

    @if (dashboard(); as data) {
      <h3>Dashboard Overview</h3>

      <div class="dashboard-cards">
        <div class="card">
          <h4>Total Products</h4>
          <p>{{ data.summary.totalProducts }}</p>
        </div>

        <div class="card">
          <h4>Total Stock Units</h4>
          <p>{{ data.summary.totalStockUnits }}</p>
        </div>

        <div class="card">
          <h4>Low Stock Products</h4>
          <p>{{ data.summary.lowStockProducts }}</p>
        </div>

        <div class="card">
          <h4>Out of Stock</h4>
          <p>{{ data.summary.outOfStockProducts }}</p>
        </div>

        <div class="card">
          <h4>Total Orders</h4>
          <p>{{ data.summary.totalOrders }}</p>
        </div>

        <div class="card">
          <h4>Pending Orders</h4>
          <p>{{ data.summary.pendingOrders }}</p>
        </div>

        <div class="card">
          <h4>Confirmed Orders</h4>
          <p>{{ data.summary.confirmedOrders }}</p>
        </div>

        <div class="card">
          <h4>Total Revenue</h4>
          <p>{{ data.summary.totalRevenue | currency:'INR' }}</p>
        </div>
      </div>

      <h3>Category-wise Inventory</h3>

      @if (data.categoryInventory.length > 0) {
        <table>
          <thead>
            <tr>
              <th>Category</th>
              <th>Product Count</th>
              <th>Total Stock Units</th>
            </tr>
          </thead>

          <tbody>
            @for (category of data.categoryInventory; track category.categoryId) {
              <tr>
                <td>{{ category.categoryName }}</td>
                <td>{{ category.productCount }}</td>
                <td>{{ category.totalStockUnits }}</td>
              </tr>
            }
          </tbody>
        </table>
      } @else {
        <p>No category inventory available.</p>
      }
    }
  `,
  styles: [`
    .dashboard-cards {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(180px, 1fr));
      gap: 16px;
      margin: 20px 0;
    }

    .card {
      padding: 16px;
      border: 1px solid #ddd;
      border-radius: 8px;
      background: #f8f9fa;
    }

    .card h4 {
      margin: 0 0 10px;
    }

    .card p {
      font-size: 22px;
      font-weight: bold;
      margin: 0;
    }

    table {
      width: 100%;
      border-collapse: collapse;
      margin-top: 16px;
    }

    th, td {
      border: 1px solid #ddd;
      padding: 10px;
      text-align: left;
    }

    .error {
      color: red;
    }
  `]
})
export class AdminDashboard implements OnInit {
  private dashboardService = inject(DashboardService);

  dashboard = signal<DashboardResponse | null>(null);
  loading = signal(false);
  error = signal<string | null>(null);

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.loading.set(true);
    this.error.set(null);

    this.dashboardService.getDashboard().subscribe({
      next: (response) => {
        this.dashboard.set(response);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(
          err.error?.message ?? 'Unable to load dashboard.'
        );
        this.loading.set(false);
      }
    });
  }
}
