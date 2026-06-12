import { Component, Injector, OnInit, ViewChild } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { AppComponentBase } from '@shared/common/app-component-base';
import { OrganizationServiceProxy, OrganizationListDto } from '@shared/service-proxies/service-proxies';
import { CommonTableComponent } from '@app/shared/common/common-table/common-table.component';
import { TableOption, TableColumnType, STATUS_BADGE_CLASSES } from '@app/shared/common/common-table/table.model';
import { CreateOrEditOrganizationModalComponent } from './create-or-edit-organization-modal.component';
import { map } from 'rxjs/operators';

@Component({
    templateUrl: './organization-management.component.html',
    styleUrls: ['./organization-management.component.css'],
    animations: [appModuleAnimation()]
})
export class OrganizationManagementComponent extends AppComponentBase implements OnInit {
    @ViewChild('organizationTable') organizationTable: CommonTableComponent;
    @ViewChild('createOrEditOrganizationModal', { static: true }) createOrEditOrganizationModal: CreateOrEditOrganizationModalComponent;

    tableOptions: TableOption;

    orgCode: string | undefined = undefined;
    orgName: string | undefined = undefined;
    orgType: number | undefined = undefined;
    status: number | undefined = undefined;

    constructor(
        injector: Injector,
        private _organizationService: OrganizationServiceProxy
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
                    return this._organizationService.getPagedOrganizations(
                        this.orgCode,
                        this.orgName,
                        this.orgType,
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
                    title: () => this.l('Mã tổ chức'),
                    valueRef: (row) => row ? row.orgCode : 'orgCode',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Tên tổ chức'),
                    valueRef: (row) => row ? row.orgName : 'orgName',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Loại tổ chức'),
                    valueRef: (row) => {
                        if (!row) return 'orgType';
                        if (row.orgType === 1) return this.l('Nhà cung cấp');
                        if (row.orgType === 2) return this.l('Đại lý');
                        if (row.orgType === 3) return this.l('Kho trung tâm');
                        return '';
                    },
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Tổ chức cha'),
                    valueRef: (row) => row ? row.parentOrgName : 'parentOrgName',
                    allowSort: false
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Tỉnh thành'),
                    valueRef: (row) => row ? row.province : 'province',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Người liên hệ'),
                    valueRef: (row) => row ? row.contactName : 'contactName',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Số điện thoại'),
                    valueRef: (row) => row ? row.contactPhone : 'contactPhone',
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
                    executeAsync: (row: OrganizationListDto) => this.openEditModal(row.id)
                },
                {
                    icon: 'fa-solid fa-ban',
                    title: this.l('Ngừng hoạt động'),
                    hide: (row: OrganizationListDto) => row.status !== 1,
                    executeAsync: (row: OrganizationListDto) => this.deactivate(row)
                }
            ]
        };
    }

    loadData(): void {
        if (this.organizationTable) {
            this.organizationTable.goToFirstPageAndReload();
        }
    }

    openCreateModal(): void {
        this.createOrEditOrganizationModal.show();
    }

    openEditModal(id: number): void {
        this.createOrEditOrganizationModal.show(id);
    }

    deactivate(row: OrganizationListDto): void {
        this.message.confirm(
            this.l('Bạn có chắc chắn muốn ngừng hoạt động tổ chức {0}?', row.orgName),
            this.l('Xác nhận'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this._organizationService.deactivateOrganization(row.id).subscribe(() => {
                        this.notify.success(this.l('Đã ngừng hoạt động tổ chức thành công'));
                        this.loadData();
                    });
                }
            }
        );
    }
}
