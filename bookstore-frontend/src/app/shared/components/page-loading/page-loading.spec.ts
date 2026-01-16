import { TestBed } from '@angular/core/testing';
import { PageLoadingComponent } from './page-loading';

describe('PageLoadingComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PageLoadingComponent]
    }).compileComponents();
  });

  it('should render the default label', () => {
    const fixture = TestBed.createComponent(PageLoadingComponent);
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('Carregando...');
  });

  it('should render a custom label when provided', () => {
    const fixture = TestBed.createComponent(PageLoadingComponent);
    fixture.componentRef.setInput('label', 'Buscando dados');
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('Buscando dados');
  });
});