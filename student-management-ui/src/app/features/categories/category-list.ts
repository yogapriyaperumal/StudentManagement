import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CategoryService } from './../../services/category.service';
import { Category } from './../../models/category';
import { map } from 'rxjs';

@Component({
  selector: 'app-category-list',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './category-list.html'
})
export class CategoryList implements OnInit {
  private service = inject(CategoryService);

  categories: Category[] = [];
  categoryName = '';
  editId: number | null = null;
  error = '';

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.service.getAll().subscribe({
      next: data => {
        this.categories = data;
        this.error = '';
      },
      error: () => this.error = 'Unable to load categories.'
    });
  }

  saveCategory(): void {
    const name = this.categoryName.trim();

    if (!name) {
      this.error = 'Category name is required.';
      return;
    }

    const request = { categoryName: name };

    const operation = this.editId === null
  ? this.service.create(request).pipe(
      map((): void => undefined)
    )
  : this.service.update(this.editId, request);
  
    operation.subscribe({
      next: () => {
        this.resetForm();
        this.loadCategories();
      },
      error: err => {
        this.error = err.error?.message ?? 'Unable to save category.';
      }
    });
  }

  editCategory(category: Category): void {
    this.editId = category.categoryId;
    this.categoryName = category.categoryName;
    this.error = '';
  }

  deleteCategory(id: number): void {
    if (!confirm('Are you sure you want to delete this category?')) return;

    this.service.delete(id).subscribe({
      next: () => this.loadCategories(),
      error: err => {
        this.error = err.error?.message ?? 'Unable to delete category.';
      }
    });
  }

  resetForm(): void {
    this.categoryName = '';
    this.editId = null;
    this.error = '';
  }
}