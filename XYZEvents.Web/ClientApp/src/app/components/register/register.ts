import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { Router } from '@angular/router';
import { Footer } from '../layout/footer/footer';

@Component({
  standalone: true,
  selector: 'app-register',
  templateUrl: './register.html',
  styleUrl: './register.scss',
  imports: [CommonModule, FormsModule, ReactiveFormsModule, Footer]
})
export class Register {
  registerForm: FormGroup;
  loading: boolean = false;
  errorMsg: string = '';
  successMsg: string = '';

  constructor(private fb: FormBuilder, private authService: AuthService, private router: Router) {
    this.registerForm = this.fb.group({
      fullName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required]
    });



  }
  goToLogin() {
    this.router.navigate(['/login']);
  }
  onSubmit() {
    if (this.registerForm.invalid) return;

    this.loading = true;
    this.errorMsg = '';
    this.successMsg = '';

    this.authService.register(this.registerForm.value).subscribe({
      next: (res: any) => {
        this.successMsg = 'Registration completed successfully 🎉';
        this.registerForm.reset();
        this.loading = false;
        setTimeout(() => this.router.navigate(['/login']), 1500); // Redirect automatically.
      },
      error: (err: any) => {
        // Display a readable error message instead of [object Object].
        const message = err?.error?.message;
        this.errorMsg = typeof message === 'string' && !/\p{Script=Arabic}/u.test(message)
          ? message
          : 'An error occurred while registering ❌';
        this.loading = false;
      }
    });
  }


}
