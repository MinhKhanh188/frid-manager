import { Component, EventEmitter, Injector, Input, OnInit, Output, ViewChild } from '@angular/core';
import { CreateOrEditFileAttachmentDto, FileServiceProxy } from '@shared/service-proxies/service-proxies';
import { FileUpload } from 'primeng/fileupload';
import { AppComponentBase } from 'shared/common/app-component-base';

@Component({
    selector: 'app-upload-file-common',
    templateUrl: './upload-file-common.component.html',
    styleUrls: ['./upload-file-common.component.css'],
})
export class UploadFileCommonComponent extends AppComponentBase implements OnInit {
    @Input() multiple = false;
    @Input() acceptedTypes = '*/*';
    @Input() uploadUrl = '/api/upload';

    @Input() uploadedFiles: CreateOrEditFileAttachmentDto[] = []; // từ DB
    @Input() title = 'UploadFile';
    @Input() type;

    @Output() fileChange: EventEmitter<any> = new EventEmitter<any>();

    allFiles: CreateOrEditFileAttachmentDto[] = []; // danh sách đang hiển thị
    deletedFiles: CreateOrEditFileAttachmentDto[] = []; // file từ DB đã bị xoá

    @ViewChild('fileUploader', { static: false }) fileUploader: FileUpload;

    constructor( injector: Injector, private _uploadFileServiceProxy: FileServiceProxy) {
        super(injector);
    }
    ngOnInit(): void {
        this.uploadedFiles = this.uploadedFiles ?? [];
        this.allFiles = [...this.uploadedFiles];
    }

    onFileChange(event: any): void {
        const selectedFiles: File[] = Array.from(event.files);

        if (!selectedFiles?.length) return;

        const uploadPayload = selectedFiles.map((file) => ({
            data: file,
            fileName: file.name,
        }));

        this._uploadFileServiceProxy.uploadMultiple(uploadPayload).subscribe((uploadedDtos) => {
            if (!this.multiple) {
                this.allFiles = [...uploadedDtos]; // Ghi đè
            } else {
                this.allFiles.push(...uploadedDtos); // Thêm nếu multiple
            }
            this.fileChange.emit(null);
        });
        this.fileUploader.clear();
    }

    removeFile(index: number): void {
        const removedFile = this.allFiles.splice(index, 1)[0];

        // Nếu file từ DB thì lưu vào danh sách xoá
        if (removedFile.id) {
            this.deletedFiles.push(removedFile);
        }
    }

    getFileChanges(): { added: CreateOrEditFileAttachmentDto[]; deleted: CreateOrEditFileAttachmentDto[] } {
        const added = this.allFiles.filter((f) => !f.id);
        const deleted = this.deletedFiles;
        return { added, deleted };
    }
}
