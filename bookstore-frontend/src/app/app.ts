import { ChangeDetectionStrategy, Component } from '@angular/core';
import { AppLayoutComponent } from './layout/app-layout';

@Component({
  selector: 'app-root',
  imports: [AppLayoutComponent],
  templateUrl: './app.html',
  styleUrl: './app.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class App {
}
