import { TestBed } from '@angular/core/testing';
import { FormControl, Validators } from '@angular/forms';
import { By } from '@angular/platform-browser';
import { FieldErrorsComponent } from './field-errors';

describe('FieldErrorsComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FieldErrorsComponent]
    }).compileComponents();
  });

  it('should render required validation message when touched', () => {
    const fixture = TestBed.createComponent(FieldErrorsComponent);
    const control = new FormControl('', { validators: Validators.required });

    control.markAsTouched();
    control.updateValueAndValidity({ emitEvent: false });
    fixture.componentRef.setInput('control', control);
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('Campo obrigatório.');
  });

  it('should render API validation messages', () => {
    const fixture = TestBed.createComponent(FieldErrorsComponent);
    const control = new FormControl('Valor');

    fixture.componentRef.setInput('control', control);
    control.markAsTouched();
    control.setErrors({ api: ['Erro da API'] });
    fixture.detectChanges();

    const items = fixture.debugElement.queryAll(By.css('li'));
    const messages = items.map((item) => item.nativeElement.textContent.trim());
    expect(messages).toContain('Erro da API');
  });

  it('should clear messages when control is removed', () => {
    const fixture = TestBed.createComponent(FieldErrorsComponent);
    const control = new FormControl('', { validators: Validators.required });

    control.markAsTouched();
    control.updateValueAndValidity({ emitEvent: false });
    fixture.componentRef.setInput('control', control);
    fixture.detectChanges();

    fixture.componentRef.setInput('control', null);
    fixture.detectChanges();

    expect(fixture.debugElement.query(By.css('ul'))).toBeNull();
  });
});