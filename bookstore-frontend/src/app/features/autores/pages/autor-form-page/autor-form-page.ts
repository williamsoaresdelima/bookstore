import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { CardModule } from 'primeng/card';
import { AutoresApi } from '../../../../core/api/resources/autores.api';
import { ToastService } from '../../../../core/ui/toast.service';
import { getProblemValidationErrors } from '../../../../core/api/api-problem-details';
import { applyApiValidationErrorsToForm, clearApiValidationErrors } from '../../../../core/forms/api-validation-errors';
import { FieldErrorsComponent } from '../../../../shared/components/field-errors/field-errors';

type AutorForm = {
  nome: FormControl<string>;
};

@Component({
  selector: 'app-autor-form-page',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    ButtonModule,
    InputTextModule,
    CardModule,
    FieldErrorsComponent
  ],
  templateUrl: './autor-form-page.html',
  styleUrl: './autor-form-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AutorFormPageComponent {
  private readonly api = inject(AutoresApi);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly toast = inject(ToastService);

  protected readonly saving = signal(false);
  protected readonly codAu = computed(() => {
    const raw = this.route.snapshot.paramMap.get('codAu');
    return raw ? Number(raw) : null;
  });

  protected readonly isEdit = computed(() => this.codAu() != null);

  protected readonly form = new FormGroup<AutorForm>({
    nome: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(40)]
    })
  });

  constructor() {
    const id = this.codAu();
    if (id != null) {
      this.api.get(id).subscribe({
        next: (dto) => {
          this.form.patchValue({ nome: dto.nome });
        }
      });
    }
  }

  submit() {
    clearApiValidationErrors(this.form);
    this.form.markAllAsTouched();
    if (this.form.invalid) return;

    this.saving.set(true);

    const payload = { nome: this.form.controls.nome.value };
    const id = this.codAu();

    const request$ = id == null ? this.api.create(payload) : this.api.update(id, payload);

    request$.subscribe({
      next: () => {
        this.saving.set(false);
        this.toast.success(this.isEdit() ? 'Autor atualizado' : 'Autor criado');
        void this.router.navigate(['/autores']);
      },
      error: (err: unknown) => {
        this.saving.set(false);
        if (err instanceof HttpErrorResponse && err.status === 400) {
          const validation = getProblemValidationErrors(err.error);
          if (validation) {
            applyApiValidationErrorsToForm(this.form, validation);
            return;
          }
        }
      }
    });
  }
}
