import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { CategoryService } from './category.service';
import { Category } from '../models/category';
import { environment } from '../../environments/environment';

describe('CategoryService', () => {
  let service: CategoryService;
  let httpMock: HttpTestingController;

  const apiUrl = `${environment.apiUrl}/categories`;

  const mockCategory: Category = {
    categoryId: 1,
    categoryName: 'Electronics'
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        CategoryService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(CategoryService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should get all categories', () => {
    service.getAll().subscribe(data => {
      expect(data).toEqual([mockCategory]);
    });

    const req = httpMock.expectOne(apiUrl);
    expect(req.request.method).toBe('GET');
    req.flush([mockCategory]);
  });

  it('should create a category', () => {
    const request = { categoryName: 'Electronics' };

    service.create(request).subscribe(data => {
      expect(data).toEqual(mockCategory);
    });

    const req = httpMock.expectOne(apiUrl);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(request);
    req.flush(mockCategory);
  });

  it('should update a category', () => {
    const request = { categoryName: 'Updated Electronics' };

    service.update(1, request).subscribe();

    const req = httpMock.expectOne(`${apiUrl}/1`);
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual(request);
    req.flush(null);
  });

  it('should delete a category', () => {
    service.delete(1).subscribe();

    const req = httpMock.expectOne(`${apiUrl}/1`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });

  it('should handle HTTP errors', () => {
    let errorStatus = 0;

    service.getAll().subscribe({
      error: error => errorStatus = error.status
    });

    const req = httpMock.expectOne(apiUrl);
    req.flush('Server error', {
      status: 500,
      statusText: 'Internal Server Error'
    });

    expect(errorStatus).toBe(500);
  });
});