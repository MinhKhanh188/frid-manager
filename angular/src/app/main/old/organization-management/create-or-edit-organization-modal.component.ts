import { Component, ViewChild, Injector, Output, EventEmitter, OnInit } from '@angular/core';
import { finalize } from 'rxjs/operators';
import { OrganizationServiceProxy, CreateOrUpdateOrganizationInput } from '@shared/service-proxies/service-proxies';
import { AppComponentBase } from '@shared/common/app-component-base';
import { ModalDirective } from 'ngx-bootstrap/modal';
import { DateTime } from 'luxon';
import { Observable } from 'rxjs';

@Component({
    selector: 'createOrEditOrganizationModal',
    templateUrl: './create-or-edit-organization-modal.component.html'
})
export class CreateOrEditOrganizationModalComponent extends AppComponentBase implements OnInit {
    @ViewChild('createOrEditModal', { static: true }) modal: ModalDirective;
    @Output() modalSave: EventEmitter<any> = new EventEmitter<any>();

    active = false;
    saving = false;

    organization: CreateOrUpdateOrganizationInput = new CreateOrUpdateOrganizationInput();
    contractDateString: string | undefined;

    constructor(
        injector: Injector,
        private _organizationService: OrganizationServiceProxy
    ) {
        super(injector);
    }

    ngOnInit(): void {}

    show(organizationId?: number): void {
        this.contractDateString = undefined;
        if (!organizationId) {
            this.organization = new CreateOrUpdateOrganizationInput();
            this.organization.id = undefined;
            this.active = true;
            this.modal.show();
        } else {
            this._organizationService.getOrganizationDetail(organizationId).subscribe(result => {
                this.organization = new CreateOrUpdateOrganizationInput();
                this.organization.id = result.id;
                this.organization.orgCode = result.orgCode;
                this.organization.orgName = result.orgName;
                this.organization.orgType = result.orgType;
                this.organization.parentOrgId = result.parentOrgId;
                this.organization.contractNo = result.contractNo;
                this.organization.contractDate = result.contractDate;
                this.organization.contactName = result.contactName;
                this.organization.contactPhone = result.contactPhone;
                this.organization.contactEmail = result.contactEmail;
                this.organization.province = result.province;
                this.organization.district = result.district;
                this.organization.addressLine = result.addressLine;

                if (result.contractDate) {
                    this.contractDateString = result.contractDate.toISODate();
                }

                this.active = true;
                this.modal.show();
            });
        }
    }

    save(): void {
        this.saving = true;

        if (this.contractDateString) {
            this.organization.contractDate = DateTime.fromISO(this.contractDateString);
        } else {
            this.organization.contractDate = undefined;
        }

        const action: Observable<any> = this.organization.id
            ? this._organizationService.updateOrganization(this.organization)
            : this._organizationService.createOrganization(this.organization);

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
