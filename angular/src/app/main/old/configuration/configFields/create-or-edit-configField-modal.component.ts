import { Component, ViewChild, Injector, Output, EventEmitter, OnInit, ElementRef} from '@angular/core';
import { finalize } from 'rxjs/operators';
import { ConfigFieldsServiceProxy, CreateOrEditConfigFieldDto } from '@shared/service-proxies/service-proxies';
import { AppComponentBase } from '@shared/common/app-component-base';
import { ModalDirective } from 'ngx-bootstrap/modal';




@Component({
    selector: 'createOrEditConfigFieldModal',
    templateUrl: './create-or-edit-configField-modal.component.html'
})
export class CreateOrEditConfigFieldModalComponent extends AppComponentBase implements OnInit{
   
    @ViewChild('createOrEditModal', { static: true }) modal: ModalDirective;

    @Output() modalSave: EventEmitter<any> = new EventEmitter<any>();

    active = false;
    saving = false;

    configField: CreateOrEditConfigFieldDto = new CreateOrEditConfigFieldDto();




    constructor(
        injector: Injector,
        private _configFieldsServiceProxy: ConfigFieldsServiceProxy
    ) {
        super(injector);
    }
    
    show(configFieldId?: number): void {
    

        if (!configFieldId) {
            this.configField = new CreateOrEditConfigFieldDto();
            this.configField.id = configFieldId;


            this.active = true;
            this.modal.show();
        } else {
            this._configFieldsServiceProxy.getConfigFieldForEdit(configFieldId).subscribe(result => {
                this.configField = result.configField;



                this.active = true;
                this.modal.show();
            });
        }
        
        
    }

    save(): void {
            this.saving = true;
            
			
			
            this._configFieldsServiceProxy.createOrEdit(this.configField)
             .pipe(finalize(() => { this.saving = false;}))
             .subscribe(() => {
                this.notify.info(this.l('SavedSuccessfully'));
                this.close();
                this.modalSave.emit(null);
             });
    }













    close(): void {
        this.active = false;
        this.modal.hide();
    }
    
     ngOnInit(): void {
        
     }    
}
