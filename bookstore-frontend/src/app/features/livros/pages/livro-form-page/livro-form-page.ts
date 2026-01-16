import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { AbstractControl, ValidationErrors } from '@angular/forms';
import { FormArray, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { forkJoin } from 'rxjs';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { InputTextModule } from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { MultiSelectModule } from 'primeng/multiselect';

import { AutoresApi } from '../../../../core/api/resources/autores.api';
import { AssuntosApi } from '../../../../core/api/resources/assuntos.api';
import { CanaisCompraApi } from '../../../../core/api/resources/canais-compra.api';
import { LivrosApi } from '../../../../core/api/resources/livros.api';
import { ToastService } from '../../../../core/ui/toast.service';
import { getProblemValidationErrors } from '../../../../core/api/api-problem-details';
import {
  applyApiValidationErrorsToForm,
  clearApiValidationErrors
} from '../../../../core/forms/api-validation-errors';
import type { AutorDto } from '../../../../core/models/autor.models';
import type { AssuntoDto } from '../../../../core/models/assunto.models';
import type { CanalCompraDto } from '../../../../core/models/canal-compra.models';
import type { LivroDto, UpsertLivroModel } from '../../../../core/models/livro.models';
import { FieldErrorsComponent } from '../../../../shared/components/field-errors/field-errors';
import { PageLoadingComponent } from '../../../../shared/components/page-loading/page-loading';

type SelectOption = { label: string; value: number };

type LivroPrecoForm = {
  canalCodCanal: FormControl<number>;
  preco: FormControl<number>;
};

type LivroForm = {
  titulo: FormControl<string>;
  editora: FormControl<string>;
  edicao: FormControl<number>;
  anoPublicacao: FormControl<string>;
  autorIds: FormControl<number[]>;
  assuntoIds: FormControl<number[]>;
  precos: FormArray<FormGroup<LivroPrecoForm>>;
};

function yearValidator(control: AbstractControl<string>): ValidationErrors | null {
  const value = String(control.value ?? '').trim();
  if (!value) return null;
  return /^\d{4}$/.test(value) ? null : { year: true };
}

export function buildUpsertLivroModel(form: FormGroup<LivroForm>): UpsertLivroModel {
  return {
    titulo: form.controls.titulo.value,
    editora: form.controls.editora.value,
    edicao: form.controls.edicao.value,
    anoPublicacao: form.controls.anoPublicacao.value,
    autorIds: form.controls.autorIds.value,
    assuntoIds: form.controls.assuntoIds.value,
    precos: form.controls.precos.controls.map((g) => ({
      canalCodCanal: g.controls.canalCodCanal.value,
      preco: g.controls.preco.value
    }))
  };
}

@Component({
  selector: 'app-livro-form-page',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    ButtonModule,
    CardModule,
    InputTextModule,
    InputNumberModule,
    MultiSelectModule,
    FieldErrorsComponent,
    PageLoadingComponent
  ],
  templateUrl: './livro-form-page.html',
  styleUrl: './livro-form-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class LivroFormPageComponent {
  private readonly autoresApi = inject(AutoresApi);
  private readonly assuntosApi = inject(AssuntosApi);
  private readonly canaisApi = inject(CanaisCompraApi);
  private readonly livrosApi = inject(LivrosApi);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly toast = inject(ToastService);

  protected readonly loading = signal(true);
  protected readonly saving = signal(false);

  protected readonly codL = computed(() => {
    const raw = this.route.snapshot.paramMap.get('codL');
    return raw ? Number(raw) : null;
  });

  protected readonly isEdit = computed(() => this.codL() != null);

  protected readonly autores = signal<AutorDto[]>([]);
  protected readonly assuntos = signal<AssuntoDto[]>([]);
  protected readonly canais = signal<CanalCompraDto[]>([]);

  protected readonly autorOptions = computed<SelectOption[]>(() =>
    this.autores().map((a) => ({ label: a.nome, value: a.codAu }))
  );
  protected readonly assuntoOptions = computed<SelectOption[]>(() =>
    this.assuntos().map((a) => ({ label: a.descricao, value: a.codAs }))
  );

  protected readonly form = new FormGroup<LivroForm>({
    titulo: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(40)]
    }),
    editora: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(40)]
    }),
    edicao: new FormControl(1, {
      nonNullable: true,
      validators: [Validators.required, Validators.min(1)]
    }),
    anoPublicacao: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(4), Validators.maxLength(4), yearValidator]
    }),
    autorIds: new FormControl<number[]>([], {
      nonNullable: true,
      validators: [Validators.required]
    }),
    assuntoIds: new FormControl<number[]>([], {
      nonNullable: true,
      validators: [Validators.required]
    }),
    precos: new FormArray<FormGroup<LivroPrecoForm>>([])
  });

  constructor() {
    const id = this.codL();

    const lookups$ = forkJoin({
      autores: this.autoresApi.list(1, 1000),
      assuntos: this.assuntosApi.list(1, 1000),
      canais: this.canaisApi.list(1, 1000)
    });

    lookups$.subscribe({
      next: (res) => {
        this.autores.set(res.autores.items);
        this.assuntos.set(res.assuntos.items);
        this.canais.set(res.canais.items);

        this.rebuildPricesControls(res.canais.items);

        if (id != null) {
          this.loadLivro(id);
        } else {
          this.loading.set(false);
        }
      },
      error: () => {
        this.loading.set(false);
      }
    });
  }

  submit() {
    clearApiValidationErrors(this.form);
    this.form.markAllAsTouched();

    // Enforce at least one author/subject selected
    if ((this.form.controls.autorIds.value?.length ?? 0) < 1) {
      this.form.controls.autorIds.setErrors({ ...(this.form.controls.autorIds.errors ?? {}), required: true });
    }
    if ((this.form.controls.assuntoIds.value?.length ?? 0) < 1) {
      this.form.controls.assuntoIds.setErrors({ ...(this.form.controls.assuntoIds.errors ?? {}), required: true });
    }

    if (this.form.invalid) return;

    this.saving.set(true);
    const payload = buildUpsertLivroModel(this.form);
    const id = this.codL();

    const request$ = id == null ? this.livrosApi.create(payload) : this.livrosApi.update(id, payload);

    request$.subscribe({
      next: () => {
        this.saving.set(false);
        this.toast.success(this.isEdit() ? 'Livro atualizado' : 'Livro criado');
        void this.router.navigate(['/livros']);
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

  private loadLivro(id: number) {
    this.livrosApi.get(id).subscribe({
      next: (dto) => {
        this.patchFromLivro(dto);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
      }
    });
  }

  private rebuildPricesControls(canais: CanalCompraDto[]) {
    const fa = this.form.controls.precos;
    fa.clear();

    for (const canal of canais) {
      fa.push(
        new FormGroup<LivroPrecoForm>({
          canalCodCanal: new FormControl(canal.codCanal, { nonNullable: true }),
          preco: new FormControl(0, { nonNullable: true, validators: [Validators.min(0)] })
        })
      );
    }
  }

  private patchFromLivro(dto: LivroDto) {
    this.form.patchValue({
      titulo: dto.titulo,
      editora: dto.editora,
      edicao: dto.edicao,
      anoPublicacao: dto.anoPublicacao,
      autorIds: dto.autores.map((a) => a.codAu),
      assuntoIds: dto.assuntos.map((a) => a.codAs)
    });

    const priceByChannel = new Map(dto.precos.map((p) => [p.codCanal, p.preco] as const));
    for (const group of this.form.controls.precos.controls) {
      const canalId = group.controls.canalCodCanal.value;
      const preco = priceByChannel.get(canalId) ?? 0;
      group.controls.preco.setValue(preco);
    }
  }
}
