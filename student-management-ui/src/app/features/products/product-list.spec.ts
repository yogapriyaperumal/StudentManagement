
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';

import { ProductList } from './product-list';
import { ProductService } from './../../services/product.service';
import { CategoryService } from './../../services/category.service';
import { Product } from './../../models/product';
import { Category } from './../../models/category';
import { PagedProductResponse } from './../../models/paged-product-response';

describe('ProductList', () => {
  let component: ProductList;
  let fixture: ComponentFixture<ProductList>;

  let productService: {
    search: ReturnType<typeof vi.fn>;
    create: ReturnType<typeof vi.fn>;
    update: ReturnType<typeof vi.fn>;
    delete: ReturnType<typeof vi.fn>;
  };

  let categoryService: {
    getAll: ReturnType<typeof vi.fn>;
  };

  const mockCategory: Category = {
    categoryId: 1,
    categoryName: 'Electronics'
  };

  const mockProduct: Product = {
    productId: 1,
    productName: 'Laptop',
    description: 'Dell Laptop',
    price: 50000,
    stockQuantity: 10,
    categoryId: 1,
    categoryName: 'Electronics'
  };

  const mockPagedResponse: PagedProductResponse = {
    products: [mockProduct],
    totalCount: 1,
    pageNumber: 1,
    pageSize: 5,
    totalPages: 1,
    hasPreviousPage: false,
    hasNextPage: false
  };

  beforeEach(() => {
    productService = {
      search: vi.fn().mockReturnValue(of(mockPagedResponse)),
      create: vi.fn().mockReturnValue(of(mockProduct)),
      update: vi.fn().mockReturnValue(of(void 0)),
      delete: vi.fn().mockReturnValue(of(void 0))
    };

    categoryService = {
      getAll: vi.fn().mockReturnValue(of([mockCategory]))
    };

    TestBed.configureTestingModule({
      imports: [ProductList],
      providers: [
        { provide: ProductService, useValue: productService },
        { provide: CategoryService, useValue: categoryService }
      ]
    });

    fixture = TestBed.createComponent(ProductList);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should load products during initialization', () => {
    expect(productService.search).toHaveBeenCalled();
    expect(component.products).toEqual([mockProduct]);
    expect(component.totalCount).toBe(1);
  });

  it('should load categories during initialization', () => {
    expect(categoryService.getAll).toHaveBeenCalled();
    expect(component.categories).toEqual([mockCategory]);
  });

  it('should display product details', () => {
    expect(fixture.nativeElement.textContent).toContain('Laptop');
    expect(fixture.nativeElement.textContent).toContain('Electronics');
  });

  it('should reject invalid product details', () => {
    component.productName = '';
    component.saveProduct();

    expect(component.error).toBe(
      'Enter valid product details and select a category.'
    );
    expect(productService.create).not.toHaveBeenCalled();
  });

  it('should create a product', () => {
    component.productName = ' Laptop ';
    component.description = ' Dell Laptop ';
    component.price = 50000;
    component.stockQuantity = 10;
    component.categoryId = 1;

    component.saveProduct();

    expect(productService.create).toHaveBeenCalledWith({
      productName: 'Laptop',
      description: 'Dell Laptop',
      price: 50000,
      stockQuantity: 10,
      categoryId: 1
    });

    expect(component.productName).toBe('');
    expect(productService.search).toHaveBeenCalledTimes(2);
  });

  it('should update an existing product', () => {
    component.editId = 1;
    component.productName = 'Updated Laptop';
    component.description = 'Updated description';
    component.price = 55000;
    component.stockQuantity = 8;
    component.categoryId = 1;

    component.saveProduct();

    expect(productService.update).toHaveBeenCalledWith(1, {
      productName: 'Updated Laptop',
      description: 'Updated description',
      price: 55000,
      stockQuantity: 8,
      categoryId: 1
    });

    expect(component.editId).toBeNull();
  });

  it('should populate the form when editing a product', () => {
    component.editProduct(mockProduct);

    expect(component.editId).toBe(1);
    expect(component.productName).toBe('Laptop');
    expect(component.price).toBe(50000);
    expect(component.categoryId).toBe(1);
  });

  it('should delete a product after confirmation', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);

    component.deleteProduct(1);

    expect(productService.delete).toHaveBeenCalledWith(1);
  });

  it('should show an error when loading products fails', () => {
    productService.search.mockReturnValue(
      throwError(() => new Error('Server error'))
    );

    component.loadProducts();

    expect(component.error).toBe('Unable to load products.');
    expect(component.loading).toBe(false);
  });

  it('should show an error when saving a product fails', () => {
    productService.create.mockReturnValue(
      throwError(() => ({
        error: { message: 'Invalid category.' }
      }))
    );

    component.productName = 'Laptop';
    component.price = 50000;
    component.stockQuantity = 10;
    component.categoryId = 1;

    component.saveProduct();

    expect(component.error).toBe('Invalid category.');
  });
});
