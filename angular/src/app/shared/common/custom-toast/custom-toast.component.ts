import { Component } from '@angular/core';
import { Toast, ToastPackage, ToastrService } from 'ngx-toastr';

interface ToastData {
  imageUrl: string;
  time: string;
  title: string;
  message: string;
}

@Component({
  selector: 'custom-toast-component',
  templateUrl: './custom-toast.component.html',
  styleUrls: ['./custom-toast.component.css']
})
export class CustomToastComponent extends Toast {

  customData: ToastData;

  constructor(
    protected toastrService: ToastrService,
    public toastPackage: ToastPackage
  ) {
    super(toastrService, toastPackage);
    // console.log('customData', this.customData);
  }
  
}
