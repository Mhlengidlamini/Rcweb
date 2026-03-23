import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../services/api.service';

@Component({
  selector: 'app-tutors',
  templateUrl: './tutors.component.html',
  styleUrls: ['./tutors.component.scss']
})
export class TutorsComponent implements OnInit {
  data: any[] = [];
  message = '';

  constructor(private readonly api: ApiService) {}

  ngOnInit(): void {
    this.api.tutorsByFaculty().subscribe({
      next: (res) => (this.data = res),
      error: () => (this.message = 'Failed to load tutors.')
    });
  }
}
