
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { map } from 'rxjs';

import { ProductService } from './../../services/product.service';
import { CategoryService } from './../../services/category.service';
import { Product } from './../../models/product';
import { Category } from './../../models/category';
import { ProductSearch } from './../../models/product-search';
import { PagedProductResponse } from './../../models/paged-product-response';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './product-list.html'
})
export class ProductList implements OnInit {

  private productService = inject(ProductService);
  private categoryService = inject(CategoryService);

  products: Product[] = [];
  categories: Category[] = [];

  // Product form fields
  productName = '';
  description = '';
  price: number | null = null;
  stockQuantity: number | null = null;
  categoryId: number | null = null;

  editId: number | null = null;

  // Search and filter fields
  searchTerm = '';
  filterCategoryId: number | null = null;
  minPrice: number | null = null;
  maxPrice: number | null = null;

  // Sorting
  sortBy = 'name';
  sortOrder = 'asc';

  // Pagination
  pageNumber = 1;
  pageSize = 5;
  totalCount = 0;
  totalPages = 0;
  hasPreviousPage = false;
  hasNextPage = false;

  loading = false;
  error = '';

  ngOnInit(): void {
    this.loadCategories();
    this.loadProducts();
  }

  loadCategories(): void {
    this.categoryService.getAll().subscribe({
      next: data => this.categories = data,
      error: () => this.error = 'Unable to load categories.'
    });
  }

  // Load products using search API
  loadProducts(): void {
    this.loading = true;
    this.error = '';

    const search: ProductSearch = {
      searchTerm: this.searchTerm.trim(),
      ...(this.filterCategoryId !== null
        ? { categoryId: this.filterCategoryId }
        : {}),
      ...(this.minPrice !== null
        ? { minPrice: this.minPrice }
        : {}),
      ...(this.maxPrice !== null
        ? { maxPrice: this.maxPrice }
        : {}),
      pageNumber: this.pageNumber,
      pageSize: this.pageSize,
      sortBy: this.sortBy,
      sortOrder: this.sortOrder
    };

    this.productService.search(search).subscribe({
      next: (response: PagedProductResponse) => {
        this.products = response.products;
        this.totalCount = response.totalCount;
        this.totalPages = response.totalPages;
        this.hasPreviousPage = response.hasPreviousPage;
        this.hasNextPage = response.hasNextPage;
        this.loading = false;
      },
      error: err => {
        this.error = err.error?.message ?? 'Unable to load products.';
        this.loading = false;
      }
    });
  }

  // Apply filters from the first page
  applyFilters(): void {
    this.pageNumber = 1;
    this.loadProducts();
  }

  // Clear all search filters
  clearFilters(): void {
    this.searchTerm = '';
    this.filterCategoryId = null;
    this.minPrice = null;
    this.maxPrice = null;
    this.sortBy = 'name';
    this.sortOrder = 'asc';
    this.pageNumber = 1;
    this.loadProducts();
  }

  // Change page
  goToPage(page: number): void {
    if (page < 1 || page > this.totalPages) {
      return;
    }

    this.pageNumber = page;
    this.loadProducts();
  }

  // Save product
  saveProduct(): void {
    if (
      !this.productName.trim() ||
      this.price === null ||
      this.price <= 0 ||
      this.stockQuantity === null ||
      this.stockQuantity < 0 ||
      this.categoryId === null
    ) {
      this.error = 'Enter valid product details and select a category.';
      return;
    }

    const request = {
      productName: this.productName.trim(),
      description: this.description.trim() || null,
      price: this.price,
      stockQuantity: this.stockQuantity,
      categoryId: this.categoryId
    };

    const operation = this.editId === null
      ? this.productService.create(request).pipe(
          map((): void => undefined)
        )
      : this.productService.update(this.editId, request);

    operation.subscribe({
      next: () => {
        this.resetForm();
        this.loadProducts();
      },
      error: err => {
        this.error = err.error?.message ?? 'Unable to save product.';
      }
    });
  }

  // Edit product
  editProduct(product: Product): void {
    this.editId = product.productId;
    this.productName = product.productName;
    this.description = product.description ?? '';
    this.price = product.price;
    this.stockQuantity = product.stockQuantity;
    this.categoryId = product.categoryId;
    this.error = '';
  }

  // Delete product
  deleteProduct(id: number): void {
    if (!confirm('Are you sure you want to delete this product?')) {
      return;
    }

    this.productService.delete(id).subscribe({
      next: () => this.loadProducts(),
      error: err => {
        this.error = err.error?.message ?? 'Unable to delete product.';
      }
    });
  }

  // Reset product form
  resetForm(): void {
    this.productName = '';
    this.description = '';
    this.price = null;
    this.stockQuantity = null;
    this.categoryId = null;
    this.editId = null;
    this.error = '';
  }
}
