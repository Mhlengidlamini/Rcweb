import { Component, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { ApiService, SessionEventDto } from '../../services/api.service';

@Component({
  selector: 'app-events',
  templateUrl: './events.component.html',
  styleUrls: ['./events.component.scss']
})
export class EventsComponent implements OnInit {
  events: SessionEventDto[] = [];
  message = '';

  form = this.fb.group({
    subject: ['', Validators.required],
    start: ['', Validators.required],
    end: [''],
    description: [''],
    isFullDay: [false],
    themeColor: ['#2563eb']
  });

  constructor(private readonly fb: FormBuilder, private readonly api: ApiService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.api.events().subscribe({
      next: (res) => (this.events = res),
      error: () => (this.message = 'Failed to load events.')
    });
  }

  save(): void {
    if (this.form.invalid) return;
    const raw = this.form.getRawValue();
    const payload = {
      subject: raw.subject ?? '',
      start: raw.start ?? '',
      end: raw.end ?? undefined,
      description: raw.description ?? '',
      isFullDay: raw.isFullDay ?? false,
      themeColor: raw.themeColor ?? '#2563eb'
    };
    this.api.saveEvent(payload).subscribe({
      next: () => {
        this.message = 'Event saved.';
        this.form.reset({ isFullDay: false, themeColor: '#2563eb' });
        this.load();
      },
      error: () => (this.message = 'Failed to save event.')
    });
  }

  remove(id: number): void {
    this.api.deleteEvent(id).subscribe({
      next: () => this.load(),
      error: () => (this.message = 'Failed to delete event.')
    });
  }
}
