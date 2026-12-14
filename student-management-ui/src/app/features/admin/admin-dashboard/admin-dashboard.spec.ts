
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AdminDashboard } from './admin-dashboard';

describe('AdminDashboard', () => {
  let component: AdminDashboard;
  let fixture: ComponentFixture<AdminDashboard>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminDashboard]
    }).compileComponents();

    fixture = TestBed.createComponent(AdminDashboard);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the dashboard component', () => {
    expect(component).toBeTruthy();
  });

  it('should display the dashboard heading', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.querySelector('h2')?.textContent)
      .toContain('Welcome to Admin Dashboard');
  });

  it('should display the dashboard description', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.querySelector('p')?.textContent)
      .toContain('Manage categories and products from this portal.');
  });

  it('should display the heading and description together', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.querySelector('h2')).not.toBeNull();
    expect(element.querySelector('p')).not.toBeNull();
  });
});
