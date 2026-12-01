import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RegistrationService } from '../../../services/registration';
import { Registration } from '../../../models/registration';

@Component({
  selector: 'app-registration-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './registration-list.html',
  styleUrl: './registration-list.scss'
})
export class RegistrationList implements OnInit {
  private registrationService = inject(RegistrationService);

  registrations: Registration[] = [];
  loading = false;
  error = '';

  ngOnInit() {
    this.loading = true;
    this.registrationService.getAll().subscribe({
      next: registrations => {
        this.registrations = registrations;
        this.loading = false;
      },
      error: () => {
        this.error = 'Failed to load registrations.';
        this.loading = false;
      }
    });
  }
}
