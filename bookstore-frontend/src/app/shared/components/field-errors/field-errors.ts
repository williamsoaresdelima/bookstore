import { ChangeDetectionStrategy, Component, effect, input, signal } from '@angular/core';
import { AbstractControl } from '@angular/forms';
import { merge, type Observable } from 'rxjs';
import { startWith } from 'rxjs/operators';
import { apiErrorMessages } from '../../../core/forms/api-validation-errors';

@Component({
  selector: 'app-field-errors',
  imports: [],
  templateUrl: './field-errors.html',
  styleUrl: './field-errors.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class FieldErrorsComponent {
  control = input<AbstractControl | null>(null);

  protected readonly messages = signal<string[]>([]);

  constructor() {
    effect((onCleanup) => {
      const control = this.control();
      if (!control) {
        this.messages.set([]);
        return;
      }

      const sub = this.controlChanges$(control).subscribe(() => {
        this.messages.set(this.computeMessages(control));
      });

      onCleanup(() => sub.unsubscribe());
    });
  }

  private controlChanges$(control: AbstractControl): Observable<unknown> {
    // `touched` does not necessarily change `status`, so we also listen to `events`
    // when available (Angular emits touched/dirty events there).
    const maybeEvents = (control as unknown as { events?: Observable<unknown> }).events;

    const streams: Observable<unknown>[] = [control.valueChanges, control.statusChanges];
    if (maybeEvents) streams.push(maybeEvents);

    return merge(...streams).pipe(startWith(null));
  }

  private computeMessages(control: AbstractControl): string[] {
    const messages: string[] = [];

    if (control.touched && control.errors) {
      if (control.errors['required']) messages.push('Campo obrigatório.');
      if (control.errors['minlength']) messages.push('Valor muito curto.');
      if (control.errors['maxlength']) messages.push('Valor muito longo.');
      if (control.errors['min']) messages.push('Valor inválido.');
      if (control.errors['max']) messages.push('Valor inválido.');
      if (control.errors['pattern']) messages.push('Formato inválido.');
      if (control.errors['year']) messages.push('Ano deve ter 4 dígitos.');

      messages.push(...apiErrorMessages(control));
    }

    return messages;
  }
}
