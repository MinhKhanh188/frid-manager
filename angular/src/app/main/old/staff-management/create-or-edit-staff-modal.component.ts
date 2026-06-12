import { Component, ViewChild, Injector, Output, EventEmitter, OnInit } from '@angular/core';
import { finalize } from 'rxjs/operators';
import { StaffServiceProxy, CreateOrUpdateStaffInput } from '@shared/service-proxies/service-proxies';
import { AppComponentBase } from '@shared/common/app-component-base';
import { ModalDirective } from 'ngx-bootstrap/modal';
import { Observable } from 'rxjs';

@Component({
    selector: 'createOrEditStaffModal',
    templateUrl: './create-or-edit-staff-modal.component.html'
})
export class CreateOrEditStaffModalComponent extends AppComponentBase implements OnInit {
    @ViewChild('createOrEditModal', { static: true }) modal: ModalDirective;
    @Output() modalSave: EventEmitter<any> = new EventEmitter<any>();

    active = false;
    saving = false;

    staff: CreateOrUpdateStaffInput = new CreateOrUpdateStaffInput();

    constructor(
        injector: Injector,
        private _staffService: StaffServiceProxy
    ) {
        super(injector);
    }

    ngOnInit(): void {}

    show(staffId?: number): void {
        if (!staffId) {
            this.staff = new CreateOrUpdateStaffInput();
            this.staff.id = undefined;
            this.active = true;
            this.modal.show();
        } else {
            this._staffService.getStaffDetail(staffId).subscribe(result => {
                this.staff = new CreateOrUpdateStaffInput();
                this.staff.id = result.id;
                this.staff.staffCode = result.staffCode;
                this.staff.staffName = result.staffName;
                this.staff.staffType = result.staffType;
                this.staff.orgId = result.orgId;
                this.staff.username = result.username;
                this.staff.phone = result.phone;
                this.staff.email = result.email;

                this.active = true;
                this.modal.show();
            });
        }
    }

    save(): void {
        this.saving = true;

        const action: Observable<any> = this.staff.id
            ? this._staffService.updateStaff(this.staff)
            : this._staffService.createStaff(this.staff);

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
