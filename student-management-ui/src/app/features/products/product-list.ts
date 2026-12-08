import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ProductService } from './../../services/product.service';
import { CategoryService } from './../../services/category.service';
import { Product } from './../../models/product';
import { Category } from './../../models/category';
import { map } from 'rxjs';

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

  productName = '';
  description = '';
  price: number | null = null;
  stockQuantity: number | null = null;
  categoryId: number | null = null;

  editId: number | null = null;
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

  loadProducts(): void {
    this.productService.getAll().subscribe({
      next: data => this.products = data,
      error: () => this.error = 'Unable to load products.'
    });
  }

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

  editProduct(product: Product): void {
    this.editId = product.productId;
    this.productName = product.productName;
    this.description = product.description ?? '';
    this.price = product.price;
    this.stockQuantity = product.stockQuantity;
    this.categoryId = product.categoryId;
    this.error = '';
  }

  deleteProduct(id: number): void {
    if (!confirm('Are you sure you want to delete this product?')) return;

    this.productService.delete(id).subscribe({
      next: () => this.loadProducts(),
      error: err => {
        this.error = err.error?.message ?? 'Unable to delete product.';
      }
    });
  }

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