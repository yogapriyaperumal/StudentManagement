
import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { DashboardService } from './dashboard.service';
import { DashboardResponse } from '../../models/dashboard';

describe('DashboardService', () => {

  let service: DashboardService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5063/api/dashboard';

  const mockDashboard: DashboardResponse = {
    summary: {
      totalProducts: 10,
      totalStockUnits: 150,
      lowStockProducts: 2,
      outOfStockProducts: 1,
      totalOrders: 20,
      pendingOrders: 5,
      confirmedOrders: 10,
      totalRevenue: 75000
    },

    categoryInventory: [
      {
        categoryId: 1,
        categoryName: 'Electronics',
        productCount: 5,
        totalStockUnits: 100
      },
      {
        categoryId: 2,
        categoryName: 'Accessories',
        productCount: 5,
        totalStockUnits: 50
      }
    ]
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(DashboardService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  // Test 1: Service creation
  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  // Test 2: Fetch dashboard data
  it('should retrieve dashboard data from API', () => {
    service.getDashboard().subscribe(response => {
      expect(response).toEqual(mockDashboard);
    });

    const req = httpMock.expectOne(apiUrl);

    expect(req.request.method).toBe('GET');

    req.flush(mockDashboard);
  });

  // Test 3: Summary statistics
  it('should return correct dashboard summary', () => {
    service.getDashboard().subscribe(response => {
      expect(response.summary.totalProducts).toBe(10);
      expect(response.summary.totalStockUnits).toBe(150);
      expect(response.summary.lowStockProducts).toBe(2);
      expect(response.summary.outOfStockProducts).toBe(1);
    });

    const req = httpMock.expectOne(apiUrl);
    req.flush(mockDashboard);
  });

  // Test 4: Order statistics
  it('should return correct order statistics', () => {
    service.getDashboard().subscribe(response => {
      expect(response.summary.totalOrders).toBe(20);
      expect(response.summary.pendingOrders).toBe(5);
      expect(response.summary.confirmedOrders).toBe(10);
    });

    const req = httpMock.expectOne(apiUrl);
    req.flush(mockDashboard);
  });

  // Test 5: Revenue
  it('should return total revenue', () => {
    service.getDashboard().subscribe(response => {
      expect(response.summary.totalRevenue).toBe(75000);
    });

    const req = httpMock.expectOne(apiUrl);
    req.flush(mockDashboard);
  });

  // Test 6: Category inventory
  it('should return category-wise inventory data', () => {
    service.getDashboard().subscribe(response => {
      expect(response.categoryInventory.length).toBe(2);

      expect(response.categoryInventory[0].categoryName)
        .toBe('Electronics');

      expect(response.categoryInventory[0].totalStockUnits)
        .toBe(100);
    });

    const req = httpMock.expectOne(apiUrl);
    req.flush(mockDashboard);
  });

  // Test 7: Empty category inventory
  it('should handle an empty category inventory', () => {
    const emptyDashboard: DashboardResponse = {
      summary: {
        totalProducts: 0,
        totalStockUnits: 0,
        lowStockProducts: 0,
        outOfStockProducts: 0,
        totalOrders: 0,
        pendingOrders: 0,
        confirmedOrders: 0,
        totalRevenue: 0
      },
      categoryInventory: []
    };

    service.getDashboard().subscribe(response => {
      expect(response.categoryInventory).toEqual([]);
    });

    const req = httpMock.expectOne(apiUrl);
    req.flush(emptyDashboard);
  });

  // Test 8: API error
  it('should propagate dashboard API errors', () => {
    service.getDashboard().subscribe({
      next: () => {
        throw new Error('Expected an API error');
      },
      error: error => {
        expect(error.status).toBe(500);
        expect(error.error.message).toBe('Server error');
      }
    });

    const req = httpMock.expectOne(apiUrl);

    req.flush(
      { message: 'Server error' },
      {
        status: 500,
        statusText: 'Internal Server Error'
      }
    );
  });

});
