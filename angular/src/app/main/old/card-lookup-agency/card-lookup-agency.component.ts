import { Component, Injector, OnInit } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { appModuleAnimation } from '@shared/animations/routerTransition';

@Component({
    templateUrl: './card-lookup-agency.component.html',
    styleUrls: ['./card-lookup-agency.component.css'],
    animations: [appModuleAnimation()]
})
export class CardLookupAgencyComponent extends AppComponentBase implements OnInit {
    
    constructor(injector: Injector) {
        super(injector);
    }

    ngOnInit(): void {
        // Initialization business logic here
    }
}
