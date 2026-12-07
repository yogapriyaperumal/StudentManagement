import { ComponentFixture, TestBed } from '@angular/core/testing';
import { StudentList } from './student-list';

describe('StudentList', () => {

  let component: StudentList;
  let fixture: ComponentFixture<StudentList>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StudentList]
    }).compileComponents();

    fixture = TestBed.createComponent(StudentList);
    component = fixture.componentInstance;

    fixture.detectChanges();
  });

  it('should create the student list component', () => {
    expect(component).toBeTruthy();
  });

  it('should display initial students', () => {
    expect(component.students.length).toBe(2);
  });

  it('should add a new student', () => {
    component.studentName = 'Kumar';
    component.email = 'kumar@gmail.com';
    component.departmentName = 'AI & DS';

    component.addStudent();

    expect(component.students.length).toBe(3);
    expect(component.students[2].studentName).toBe('Kumar');
  });
  it('should add a student through the form', async () => {
  const compiled = fixture.nativeElement as HTMLElement;

  const nameInput = compiled.querySelector(
    'input[name="studentName"]'
  ) as HTMLInputElement;

  const emailInput = compiled.querySelector(
    'input[name="email"]'
  ) as HTMLInputElement;

  const form = compiled.querySelector('form') as HTMLFormElement;

  // Enter student details
  nameInput.value = 'Kumar';
  nameInput.dispatchEvent(new Event('input'));

  emailInput.value = 'kumar@gmail.com';
  emailInput.dispatchEvent(new Event('input'));

  await fixture.whenStable();

  // Submit the form
  form.dispatchEvent(
    new Event('submit', { bubbles: true, cancelable: true })
  );

  await fixture.whenStable();
  fixture.detectChanges();

  expect(component.students.length).toBe(3);
  expect(compiled.textContent).toContain('Kumar');
});

});