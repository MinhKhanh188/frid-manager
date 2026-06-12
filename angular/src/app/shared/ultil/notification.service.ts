import { Injectable } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { CustomToastComponent } from '../common/custom-toast/custom-toast.component';

@Injectable({ providedIn: 'root' })
export class NotificationService {
  constructor(private toastr: ToastrService) {}


  showCustom(data: any) {

    const customData = {
      title: JSON.parse(data).title,
      message: JSON.parse(data).message,
      imageUrl: JSON.parse(data).imageUrl,
      time: JSON.parse(data).time,
      type: JSON.parse(data).type
    };

    if(!customData.title) {
      return
    }

    const toastRef = this.toastr.show(
      '', '',
      {
        toastComponent: CustomToastComponent
      }
    );

    if (toastRef?.toastRef?.componentInstance) {
      (toastRef.toastRef.componentInstance as any).customData = customData;
    }
  }

}
