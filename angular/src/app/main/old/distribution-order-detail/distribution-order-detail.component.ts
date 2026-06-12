import { Component, Injector, OnInit } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { appModuleAnimation } from '@shared/animations/routerTransition';

@Component({
    templateUrl: './distribution-order-detail.component.html',
    styleUrls: ['./distribution-order-detail.component.css'],
    animations: [appModuleAnimation()]
})
export class DistributionOrderDetailComponent extends AppComponentBase implements OnInit {
    
    constructor(injector: Injector) {
        super(injector);
    }

    ngOnInit(): void {
        // Initialization business logic here
    }
}
