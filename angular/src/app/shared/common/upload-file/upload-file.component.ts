import { Component, EventEmitter, Injector, Input, OnInit, Output, ViewChild } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { CreateOrEditFileAttachmentDto } from '@shared/service-proxies/service-proxies';
import { FileUpload } from 'primeng/fileupload';
import { UploadFileCommonComponent } from './../upload-file-common/upload-file-common.component';

@Component({
    selector: 'upload-file',
    templateUrl: './upload-file.component.html',
    styleUrls: ['./upload-file.component.scss'],
})
export class UploadFileComponent extends AppComponentBase implements OnInit {
    @Input() multiple = false;
    @Input() acceptedTypes = '*/*';
    @Input() uploadUrl = '/api/upload';

    @Input() title = 'UploadFile';
    @Input() type;
    @Input() uploadedFiles: CreateOrEditFileAttachmentDto[] = []; // từ DB

    @Output() fileChange: EventEmitter<any> = new EventEmitter<any>();

    @ViewChild(UploadFileCommonComponent) uploadFileCommon: UploadFileCommonComponent;

    @ViewChild('fileUploader', { static: false }) fileUploader: FileUpload;
    allFiles: CreateOrEditFileAttachmentDto[] = []; // danh sách đang hiển thị

    constructor( injector: Injector) {
        super(injector);
    }
    ngOnInit(): void {
        this.allFiles = this.uploadFileCommon ? this.uploadFileCommon.allFiles : [];
    }

    onFileChange(event: any): void {
        this.fileChange.emit();
        this.allFiles = this.uploadFileCommon.allFiles;
    }

    removeFile(index: number): void {
        this.uploadFileCommon.removeFile(index);
    }

    getFileChanges(): { added: CreateOrEditFileAttachmentDto[]; deleted: CreateOrEditFileAttachmentDto[] } {
        return this.uploadFileCommon.getFileChanges();
    }
}
