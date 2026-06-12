import { Component, Injector, OnInit, ViewChild } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { AppComponentBase } from '@shared/common/app-component-base';
import { DomainValueServiceProxy, DomainValueListDto } from '@shared/service-proxies/service-proxies';
import { CommonTableComponent } from '@app/shared/common/common-table/common-table.component';
import { TableOption, TableColumnType, STATUS_BADGE_CLASSES } from '@app/shared/common/common-table/table.model';
import { CreateOrEditDomainValueModalComponent } from './create-or-edit-domain-value-modal.component';
import { map } from 'rxjs/operators';

@Component({
    templateUrl: './domain-value-management.component.html',
    styleUrls: ['./domain-value-management.component.css'],
    animations: [appModuleAnimation()]
})
export class DomainValueManagementComponent extends AppComponentBase implements OnInit {
    @ViewChild('domainValueTable') domainValueTable: CommonTableComponent;
    @ViewChild('createOrEditDomainValueModal', { static: true }) createOrEditDomainValueModal: CreateOrEditDomainValueModalComponent;

    tableOptions: TableOption;

    domainType: string | undefined = undefined;
    code: string | undefined = undefined;
    status: number | undefined = undefined;

    constructor(
        injector: Injector,
        private _domainValueService: DomainValueServiceProxy
    ) {
        super(injector);
    }

    ngOnInit(): void {
        this.initTableOptions();
    }

    initTableOptions(): void {
        this.tableOptions = {
            serviceProvider: {
                searchAsync: (request) => {
                    return this._domainValueService.getPagedDomainValues(
                        this.domainType,
                        this.code,
                        this.status,
                        request.sorting,
                        request.skipCount,
                        request.maxResultCount
                    ).pipe(
                        map((response: any) => {
                            const dataContainer = response.result ? response.result : response;
                            return {
                                totalCount: dataContainer.totalCount,
                                pageSize: request.maxResultCount,
                                pageIndex: request.skipCount / request.maxResultCount,
                                items: dataContainer.items
                            };
                        })
                    );
                }
            },
            mainColumns: [
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Nhóm (Domain Type)'),
                    valueRef: (row) => row ? row.domainType : 'domainType',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Mã (Code)'),
                    valueRef: (row) => row ? row.code : 'code',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Tên hiển thị'),
                    valueRef: (row) => row ? row.name : 'name',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Giá trị'),
                    valueRef: (row) => row ? row.value : 'value',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Thứ tự sắp xếp'),
                    valueRef: (row) => row ? row.sortOrder : 'sortOrder',
                    allowSort: true
                },
                {
                    type: TableColumnType.Status,
                    title: () => this.l('Trạng thái'),
                    valueRef: (row) => row ? row.status : 'status',
                    statusMapping: [
                        { key: 1, class: STATUS_BADGE_CLASSES.SUCCESS, text: this.l('Hoạt động') },
                        { key: 0, class: STATUS_BADGE_CLASSES.DANGER, text: this.l('Ngừng hoạt động') }
                    ]
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Mô tả'),
                    valueRef: (row) => row ? row.description : 'description',
                    allowSort: false
                },
                {
                    type: TableColumnType.Date,
                    title: () => this.l('Ngày tạo'),
                    valueRef: (row) => row ? row.createdAt : 'createdAt',
                    allowSort: true
                }
            ],
            actions: [
                {
                    icon: 'fa-solid fa-pen-to-square',
                    title: this.l('Sửa'),
                    executeAsync: (row: DomainValueListDto) => this.openEditModal(row)
                },
                {
                    icon: 'fa-solid fa-ban',
                    title: this.l('Ngừng hoạt động'),
                    hide: (row: DomainValueListDto) => row.status !== 1,
                    executeAsync: (row: DomainValueListDto) => this.deactivate(row)
                }
            ]
        };
    }

    loadData(): void {
        if (this.domainValueTable) {
            this.domainValueTable.goToFirstPageAndReload();
        }
    }

    openCreateModal(): void {
        this.createOrEditDomainValueModal.show();
    }

    openEditModal(row: DomainValueListDto): void {
        this.createOrEditDomainValueModal.show(row);
    }

    deactivate(row: DomainValueListDto): void {
        this.message.confirm(
            this.l('Bạn có chắc chắn muốn ngừng hoạt động domain value {0}?', row.name),
            this.l('Xác nhận'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this._domainValueService.deactivateDomainValue(row.id).subscribe(() => {
                        this.notify.success(this.l('Đã ngừng hoạt động domain value thành công'));
                        this.loadData();
                    });
                }
            }
        );
    }
}
