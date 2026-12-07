
import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-student-list',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './student-list.html',
  styleUrl: './student-list.css'
})
export class StudentList implements OnInit, OnDestroy {

  students = [
    {
      studentId: 1,
      studentName: 'Arun',
      email: 'arun@gmail.com',
      departmentName: 'AI & DS'
    },
    {
      studentId: 2,
      studentName: 'Priya',
      email: 'priya@gmail.com',
      departmentName: 'CSE'
    }
  ];

  studentName = '';
  email = '';
  departmentName = 'AI & DS';

  ngOnInit(): void {
    console.log('Student List component initialized');

    this.loadStudents();
  }

  loadStudents(): void {
    console.log('Loading student records...');
  }

  addStudent(): void {
    const newStudent = {
      studentId: this.students.length + 1,
      studentName: this.studentName,
      email: this.email,
      departmentName: this.departmentName
    };

    this.students.push(newStudent);

    this.studentName = '';
    this.email = '';
    this.departmentName = 'AI & DS';
  }

  ngOnDestroy(): void {
    console.log('Student List component destroyed');
  }
}
