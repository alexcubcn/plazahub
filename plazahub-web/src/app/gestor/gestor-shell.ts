import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-gestor-shell',
  standalone: true,
  imports: [RouterOutlet],
  template: '<router-outlet />',
})
export class GestorShellComponent {}
