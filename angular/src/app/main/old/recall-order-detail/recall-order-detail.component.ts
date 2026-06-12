import { Component, Injector, OnInit } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { appModuleAnimation } from '@shared/animations/routerTransition';

@Component({
    templateUrl: './recall-order-detail.component.html',
    styleUrls: ['./recall-order-detail.component.css'],
    animations: [appModuleAnimation()]
})
export class RecallOrderDetailComponent extends AppComponentBase implements OnInit {
    
    constructor(injector: Injector) {
        super(injector);
    }

    ngOnInit(): void {
        // Initialization business logic here
    }
}
