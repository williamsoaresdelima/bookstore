import { Injectable, inject } from '@angular/core';
import { MessageService } from 'primeng/api';

export type ToastSeverity = 'success' | 'info' | 'warn' | 'error';

@Injectable({ providedIn: 'root' })
export class ToastService {
  private readonly messageService = inject(MessageService);

  show(severity: ToastSeverity, summary: string, detail?: string) {
    this.messageService.add({ severity, summary, detail, life: 5000 });
  }

  success(summary: string, detail?: string) {
    this.show('success', summary, detail);
  }

  error(summary: string, detail?: string) {
    this.show('error', summary, detail);
  }
}
