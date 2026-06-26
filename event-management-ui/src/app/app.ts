import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

import { AuthService } from './core/services/auth.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = 'Event Management';

  constructor(private readonly authService: AuthService) {}

  protected isAuthenticated(): boolean {
    return this.authService.isAuthenticated();
  }

  protected isOrganizer(): boolean {
    return this.authService.isOrganizer();
  }

  protected isAttendee(): boolean {
    return this.authService.getRole() === 'Attendee';
  }

  protected currentRoleLabel(): string {
    const role = this.authService.getRole();
    return role ? `${role} Mode` : 'Guest Mode';
  }

  protected logout(): void {
    this.authService.logout('manual');
  }
}
