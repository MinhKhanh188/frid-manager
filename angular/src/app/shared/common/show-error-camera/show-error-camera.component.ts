import { Component, Injector, Input } from '@angular/core';
import { MILESTONE_STATUS_CONSTANT } from '../contants/milestone-status-constant';
import { AppCustomBase } from '@shared/common/app-custom-base';

@Component({
  selector: 'app-show-error-camera',
  templateUrl: './show-error-camera.component.html',
  styleUrls: ['./show-error-camera.component.css'],
})
export class ShowErrorCameraComponent extends AppCustomBase {
  @Input() status: number;

  _MILESTONE_STATUS_CONSTANT = MILESTONE_STATUS_CONSTANT;
  constructor(injector: Injector) {
    super(injector);
  }
}
