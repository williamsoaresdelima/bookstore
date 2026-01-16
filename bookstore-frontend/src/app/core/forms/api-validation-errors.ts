import { AbstractControl } from '@angular/forms';

export type ApiValidationErrors = Record<string, string[]>;

function normalizeKey(key: string) {
  return key.replaceAll(' ', '').toLowerCase();
}

function tryFindControl(form: AbstractControl, key: string): AbstractControl | null {
  // Common shapes:
  // - "titulo"
  // - "Titulo"
  // - "autorIds"
  // - "precos[0].preco" (not mapped precisely; fallback to form-level error)
  const direct = form.get(key);
  if (direct) return direct;

  const normalized = normalizeKey(key);
  const candidates = [
    key,
    key.toLowerCase(),
    key.toUpperCase(),
    key.charAt(0).toLowerCase() + key.slice(1),
    key.charAt(0).toUpperCase() + key.slice(1)
  ];

  for (const c of candidates) {
    const control = form.get(c);
    if (control) return control;
  }

  // Try single-level match by normalized key
  if ('controls' in (form as any) && (form as any).controls) {
    const controls: Record<string, AbstractControl> = (form as any).controls;
    for (const [name, control] of Object.entries(controls)) {
      if (normalizeKey(name) === normalized) return control;
    }
  }

  return null;
}

export function applyApiValidationErrorsToForm(form: AbstractControl, errors: ApiValidationErrors) {
  // Clear previous api errors
  clearApiValidationErrors(form);

  let anyUnmapped = false;

  for (const [field, messages] of Object.entries(errors)) {
    const control = tryFindControl(form, field);
    if (control) {
      control.setErrors({ ...(control.errors ?? {}), api: messages });
      control.markAsTouched();
    } else {
      anyUnmapped = true;
    }
  }

  if (anyUnmapped) {
    form.setErrors({ ...(form.errors ?? {}), api: ['Há erros de validação no formulário.'] });
  }
}

export function clearApiValidationErrors(control: AbstractControl) {
  if (control.errors?.['api']) {
    const { api: _api, ...rest } = control.errors as any;
    control.setErrors(Object.keys(rest).length ? rest : null);
  }

  if ('controls' in (control as any) && (control as any).controls) {
    const children: Record<string, AbstractControl> = (control as any).controls;
    Object.values(children).forEach((c) => clearApiValidationErrors(c));
  }

  if (Array.isArray((control as any).controls)) {
    const children: AbstractControl[] = (control as any).controls;
    children.forEach((c) => clearApiValidationErrors(c));
  }
}

export function apiErrorMessages(control: AbstractControl | null | undefined): string[] {
  const api = control?.errors?.['api'];
  if (!api) return [];
  return Array.isArray(api) ? api : [String(api)];
}
