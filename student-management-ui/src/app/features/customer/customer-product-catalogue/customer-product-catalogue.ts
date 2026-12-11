
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { ProductService } from '../../../services/product.service';
import { CategoryService } from '../../../services/category.service';
import { CartService } from '../../../services/cart.service';

import { Product } from '../../../models/product';
import { Category } from '../../../models/category';
import { ProductSearch } from '../../../models/product-search';
import { PagedProductResponse } from '../../../models/paged-product-response';

import { RouterLink } from '@angular/router';
@Component({
  selector: 'app-customer-product-catalogue',
  standalone: true,
  imports: [FormsModule,RouterLink],
  templateUrl: './customer-product-catalogue.html'
})
export class CustomerProductCatalogue implements OnInit {

  private productService = inject(ProductService);
  private categoryService = inject(CategoryService);
  private cartService = inject(CartService);

  products: Product[] = [];
  categories: Category[] = [];

  searchTerm = '';
  categoryId: number | null = null;
  minPrice: number | null = null;
  maxPrice: number | null = null;

  sortBy = 'name';
  sortOrder = 'asc';

  pageNumber = 1;
  pageSize = 8;
  totalCount = 0;
  totalPages = 0;
  hasPreviousPage = false;
  hasNextPage = false;

  loading = false;
  error = '';
  successMessage = '';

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

  loadProducts(): void {
    this.loading = true;
    this.error = '';

    const search: ProductSearch = {
      searchTerm: this.searchTerm.trim(),
      ...(this.categoryId !== null
        ? { categoryId: this.categoryId }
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

  applyFilters(): void {
    this.pageNumber = 1;
    this.loadProducts();
  }

  clearFilters(): void {
    this.searchTerm = '';
    this.categoryId = null;
    this.minPrice = null;
    this.maxPrice = null;
    this.sortBy = 'name';
    this.sortOrder = 'asc';
    this.pageNumber = 1;
    this.loadProducts();
  }

  goToPage(page: number): void {
    if (page < 1 || page > this.totalPages) {
      return;
    }

    this.pageNumber = page;
    this.loadProducts();
  }

  addToCart(product: Product): void {
    this.error = '';
    this.successMessage = '';

    if (product.stockQuantity <= 0) {
      this.error = 'This product is out of stock.';
      return;
    }

    this.cartService.addItem({
      productId: product.productId,
      quantity: 1
    }).subscribe({
      next: () => {
        this.successMessage = `${product.productName} added to cart.`;
      },
      error: err => {
        this.error = err.error?.message ?? 'Unable to add product to cart.';
      }
    });
  }
}
