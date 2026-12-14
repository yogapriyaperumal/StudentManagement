
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { AdminDashboard } from './admin-dashboard';

describe('AdminDashboard', () => {
  let component: AdminDashboard;
  let fixture: ComponentFixture<AdminDashboard>;
  let httpMock: HttpTestingController;

  const mockDashboard = {
    summary: {
      totalProducts: 20,
      totalStockUnits: 500,
      lowStockProducts: 3,
      outOfStockProducts: 2,
      totalOrders: 50,
      pendingOrders: 10,
      confirmedOrders: 30,
      totalRevenue: 25000
    },
    categoryInventory: [
      {
        categoryId: 1,
        categoryName: 'Electronics',
        productCount: 10,
        totalStockUnits: 300
      },
      {
        categoryId: 2,
        categoryName: 'Accessories',
        productCount: 10,
        totalStockUnits: 200
      }
    ]
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminDashboard],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    }).compileComponents();

    httpMock = TestBed.inject(HttpTestingController);

    fixture = TestBed.createComponent(AdminDashboard);
    component = fixture.componentInstance;
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should create the dashboard component', () => {
    expect(component).toBeTruthy();
  });

  it('should display the welcome heading', () => {
    fixture.detectChanges();

    const element: HTMLElement = fixture.nativeElement;

    expect(element.querySelector('h2')?.textContent)
      .toContain('Welcome to Admin Dashboard');

    httpMock.expectOne('http://localhost:5063/api/dashboard')
      .flush(mockDashboard);
  });

  it('should show loading while fetching dashboard data', () => {
    fixture.detectChanges();

    expect(component.loading()).toBe(true);

    const request = httpMock.expectOne(
      'http://localhost:5063/api/dashboard'
    );

    request.flush(mockDashboard);
  });

  it('should load dashboard statistics successfully', () => {
    fixture.detectChanges();

    const request = httpMock.expectOne(
      'http://localhost:5063/api/dashboard'
    );

    request.flush(mockDashboard);

    fixture.detectChanges();

    expect(component.dashboard()).toEqual(mockDashboard);
    expect(component.loading()).toBe(false);
    expect(component.error()).toBeNull();

    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('20');
    expect(element.textContent).toContain('500');
    expect(element.textContent).toContain('25000');
  });

  it('should display category inventory', () => {
    fixture.detectChanges();

    httpMock.expectOne(
      'http://localhost:5063/api/dashboard'
    ).flush(mockDashboard);

    fixture.detectChanges();

    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Electronics');
    expect(element.textContent).toContain('Accessories');
  });

  it('should display an error when API request fails', () => {
    fixture.detectChanges();

    const request = httpMock.expectOne(
      'http://localhost:5063/api/dashboard'
    );

    request.flush(
      { message: 'Server error' },
      { status: 500, statusText: 'Server Error' }
    );

    fixture.detectChanges();

    expect(component.error()).toBe('Server error');
    expect(component.loading()).toBe(false);

    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Server error');
  });

  it('should retry loading dashboard data', () => {
    fixture.detectChanges();

    httpMock.expectOne(
      'http://localhost:5063/api/dashboard'
    ).flush(
      { message: 'Server error' },
      { status: 500, statusText: 'Server Error' }
    );

    component.loadDashboard();

    expect(component.loading()).toBe(true);

    httpMock.expectOne(
      'http://localhost:5063/api/dashboard'
    ).flush(mockDashboard);

    fixture.detectChanges();

    expect(component.dashboard()).toEqual(mockDashboard);
    expect(component.error()).toBeNull();
    expect(component.loading()).toBe(false);
  });
});
