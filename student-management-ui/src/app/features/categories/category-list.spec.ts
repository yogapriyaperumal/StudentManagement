import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';

import { CategoryList } from './category-list';
import { CategoryService } from './../../services/category.service';
import { Category } from './../../models/category';

describe('CategoryList', () => {
  let component: CategoryList;
  let fixture: ComponentFixture<CategoryList>;
  let categoryService: {
    getAll: ReturnType<typeof vi.fn>;
    create: ReturnType<typeof vi.fn>;
    update: ReturnType<typeof vi.fn>;
    delete: ReturnType<typeof vi.fn>;
  };

  const mockCategory: Category = {
    categoryId: 1,
    categoryName: 'Electronics'
  };

  beforeEach(() => {
    categoryService = {
      getAll: vi.fn().mockReturnValue(of([mockCategory])),
      create: vi.fn().mockReturnValue(of(mockCategory)),
      update: vi.fn().mockReturnValue(of(void 0)),
      delete: vi.fn().mockReturnValue(of(void 0))
    };

    TestBed.configureTestingModule({
      imports: [CategoryList],
      providers: [
        { provide: CategoryService, useValue: categoryService }
      ]
    });

    fixture = TestBed.createComponent(CategoryList);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should load categories during initialization', () => {
    expect(categoryService.getAll).toHaveBeenCalled();
    expect(component.categories).toEqual([mockCategory]);
  });

  it('should display category names', () => {
    expect(fixture.nativeElement.textContent).toContain('Electronics');
  });

  it('should show validation error when category name is empty', () => {
    component.categoryName = '   ';
    component.saveCategory();

    expect(component.error).toBe('Category name is required.');
    expect(categoryService.create).not.toHaveBeenCalled();
  });

  it('should create a category', () => {
    component.categoryName = '  Books  ';
    component.saveCategory();

    expect(categoryService.create).toHaveBeenCalledWith({
      categoryName: 'Books'
    });
    expect(component.categoryName).toBe('');
  });

  it('should update an existing category', () => {
    component.editId = 1;
    component.categoryName = 'Updated Electronics';

    component.saveCategory();

    expect(categoryService.update).toHaveBeenCalledWith(1, {
      categoryName: 'Updated Electronics'
    });
    expect(component.editId).toBeNull();
  });

  it('should populate the form when editing a category', () => {
    component.editCategory(mockCategory);

    expect(component.editId).toBe(1);
    expect(component.categoryName).toBe('Electronics');
  });

  it('should delete a category after confirmation', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);

    component.deleteCategory(1);

    expect(categoryService.delete).toHaveBeenCalledWith(1);
  });

  it('should show an error when loading categories fails', () => {
    categoryService.getAll.mockReturnValue(
      throwError(() => new Error('Server error'))
    );

    component.loadCategories();

    expect(component.error).toBe('Unable to load categories.');
  });

  it('should show an error when saving a category fails', () => {
    categoryService.create.mockReturnValue(
      throwError(() => ({
        error: { message: 'Category already exists.' }
      }))
    );

    component.categoryName = 'Electronics';
    component.saveCategory();

    expect(component.error).toBe('Category already exists.');
  });
});