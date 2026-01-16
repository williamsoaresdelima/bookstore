import { vi, type MockedObject } from "vitest";
import { TestBed } from '@angular/core/testing';
import { MessageService } from 'primeng/api';
import { ToastService } from './toast.service';

describe('ToastService', () => {
    let service: ToastService;
    let messageService: MockedObject<MessageService>;

    beforeEach(() => {
        messageService = {
            add: vi.fn().mockName("MessageService.add")
        } as MockedObject<MessageService>;

        TestBed.configureTestingModule({
            providers: [ToastService, { provide: MessageService, useValue: messageService }]
        });

        service = TestBed.inject(ToastService);
    });

    it('should delegate to MessageService with a default lifetime', () => {
        service.show('success', 'Tudo certo', 'Operação concluída');

        expect(messageService.add).toHaveBeenCalledWith({
            severity: 'success',
            summary: 'Tudo certo',
            detail: 'Operação concluída',
            life: 5000
        });
    });

    it('should expose helpers for success and error messages', () => {
        service.success('Salvo com sucesso');
        expect(messageService.add).toHaveBeenCalledWith({
            severity: 'success',
            summary: 'Salvo com sucesso',
            detail: undefined,
            life: 5000
        });

        messageService.add.mockClear();

        service.error('Falha ao salvar', 'Verifique os dados');
        expect(messageService.add).toHaveBeenCalledWith({
            severity: 'error',
            summary: 'Falha ao salvar',
            detail: 'Verifique os dados',
            life: 5000
        });
    });
});
