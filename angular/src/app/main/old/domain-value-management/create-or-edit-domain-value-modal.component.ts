import { Component, ViewChild, Injector, Output, EventEmitter, OnInit } from '@angular/core';
import { finalize } from 'rxjs/operators';
import { DomainValueServiceProxy, CreateOrUpdateDomainValueInput, DomainValueListDto } from '@shared/service-proxies/service-proxies';
import { AppComponentBase } from '@shared/common/app-component-base';
import { ModalDirective } from 'ngx-bootstrap/modal';
import { Observable } from 'rxjs';

@Component({
    selector: 'createOrEditDomainValueModal',
    templateUrl: './create-or-edit-domain-value-modal.component.html'
})
export class CreateOrEditDomainValueModalComponent extends AppComponentBase implements OnInit {
    @ViewChild('createOrEditModal', { static: true }) modal: ModalDirective;
    @Output() modalSave: EventEmitter<any> = new EventEmitter<any>();

    active = false;
    saving = false;

    domainValue: CreateOrUpdateDomainValueInput = new CreateOrUpdateDomainValueInput();

    constructor(
        injector: Injector,
        private _domainValueService: DomainValueServiceProxy
    ) {
        super(injector);
    }

    ngOnInit(): void {}

    show(row?: DomainValueListDto): void {
        if (!row) {
            this.domainValue = new CreateOrUpdateDomainValueInput();
            this.domainValue.id = undefined;
            this.domainValue.sortOrder = 0;
            this.active = true;
            this.modal.show();
        } else {
            this.domainValue = new CreateOrUpdateDomainValueInput();
            this.domainValue.id = row.id;
            this.domainValue.domainType = row.domainType;
            this.domainValue.code = row.code;
            this.domainValue.name = row.name;
            this.domainValue.value = row.value;
            this.domainValue.sortOrder = row.sortOrder;
            this.domainValue.description = row.description;

            this.active = true;
            this.modal.show();
        }
    }

    save(): void {
        this.saving = true;

        const action: Observable<any> = this.domainValue.id
            ? this._domainValueService.updateDomainValue(this.domainValue)
            : this._domainValueService.createDomainValue(this.domainValue);

        action.pipe(finalize(() => (this.saving = false))).subscribe(() => {
            this.notify.info(this.l('SavedSuccessfully'));
            this.close();
            this.modalSave.emit(null);
        });
    }

    close(): void {
        this.active = false;
        this.modal.hide();
    }
}
