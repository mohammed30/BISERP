import { Component, signal, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule],
  templateUrl: '../app.html', // Reuse the beautiful HTML I wrote
})
export class Login {
  private authService = inject(AuthService);
  private router = inject(Router);
  
  email = '';
  password = '';
  errorMessage = '';
  isLoading = false;

  onSubmit() {
    this.isLoading = true;
    this.errorMessage = '';
    
    this.authService.login({ email: this.email, password: this.password }).subscribe({
      next: (res) => {
        this.isLoading = false;
        localStorage.setItem('token', res.token);
        this.router.navigate(['/dashboard']);
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = 'خطأ في البريد الإلكتروني أو كلمة المرور';
        console.error(err);
      }
    });
  }
}
