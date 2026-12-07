
import { Component } from '@angular/core';

interface Student {
  studentId: number;
  studentName: string;
  email: string;
  departmentName: string;
}

@Component({
  selector: 'app-student-list',
  standalone: true,
  imports: [],
  templateUrl: './student-list.html',
  styleUrl: './student-list.css'
})
export class StudentList {

  // Sample student data
  students: Student[] = [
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

}
