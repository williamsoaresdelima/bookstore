import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { CardModule } from 'primeng/card';
import { AssuntosApi } from '../../../../core/api/resources/assuntos.api';
import { ToastService } from '../../../../core/ui/toast.service';
import { getProblemValidationErrors } from '../../../../core/api/api-problem-details';
import { applyApiValidationErrorsToForm, clearApiValidationErrors } from '../../../../core/forms/api-validation-errors';
import { FieldErrorsComponent } from '../../../../shared/components/field-errors/field-errors';

type AssuntoForm = {
  descricao: FormControl<string>;
};

@Component({
  selector: 'app-assunto-form-page',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    ButtonModule,
    InputTextModule,
    CardModule,
    FieldErrorsComponent
  ],
  templateUrl: './assunto-form-page.html',
  styleUrl: './assunto-form-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AssuntoFormPageComponent {
  private readonly api = inject(AssuntosApi);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly toast = inject(ToastService);

  protected readonly saving = signal(false);
  protected readonly codAs = computed(() => {
    const raw = this.route.snapshot.paramMap.get('codAs');
    return raw ? Number(raw) : null;
  });

  protected readonly isEdit = computed(() => this.codAs() != null);

  protected readonly form = new FormGroup<AssuntoForm>({
    descricao: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(20)]
    })
  });

  constructor() {
    const id = this.codAs();
    if (id != null) {
      this.api.get(id).subscribe({
        next: (dto) => {
          this.form.patchValue({ descricao: dto.descricao });
        }
      });
    }
  }

  submit() {
    clearApiValidationErrors(this.form);
    this.form.markAllAsTouched();
    if (this.form.invalid) return;

    this.saving.set(true);

    const payload = { descricao: this.form.controls.descricao.value };
    const id = this.codAs();

    const request$ = id == null ? this.api.create(payload) : this.api.update(id, payload);

    request$.subscribe({
      next: () => {
        this.saving.set(false);
        this.toast.success(this.isEdit() ? 'Assunto atualizado' : 'Assunto criado');
        void this.router.navigate(['/assuntos']);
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
