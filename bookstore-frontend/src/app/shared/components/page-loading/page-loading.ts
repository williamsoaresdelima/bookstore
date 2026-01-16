import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { ProgressSpinnerModule } from 'primeng/progressspinner';

@Component({
  selector: 'app-page-loading',
  imports: [ProgressSpinnerModule],
  templateUrl: './page-loading.html',
  styleUrl: './page-loading.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PageLoadingComponent {
  label = input('Carregando...');
}
