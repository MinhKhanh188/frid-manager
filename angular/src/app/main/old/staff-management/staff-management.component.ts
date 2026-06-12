import { Component, Injector, OnInit, ViewChild } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { AppComponentBase } from '@shared/common/app-component-base';
import { StaffServiceProxy, StaffListDto } from '@shared/service-proxies/service-proxies';
import { CommonTableComponent } from '@app/shared/common/common-table/common-table.component';
import { TableOption, TableColumnType, STATUS_BADGE_CLASSES } from '@app/shared/common/common-table/table.model';
import { CreateOrEditStaffModalComponent } from './create-or-edit-staff-modal.component';
import { map } from 'rxjs/operators';

@Component({
    templateUrl: './staff-management.component.html',
    styleUrls: ['./staff-management.component.css'],
    animations: [appModuleAnimation()]
})
export class StaffManagementComponent extends AppComponentBase implements OnInit {
    @ViewChild('staffTable') staffTable: CommonTableComponent;
    @ViewChild('createOrEditStaffModal', { static: true }) createOrEditStaffModal: CreateOrEditStaffModalComponent;

    tableOptions: TableOption;

    staffCode: string | undefined = undefined;
    staffName: string | undefined = undefined;
    staffType: number | undefined = undefined;
    orgId: number | undefined = undefined;
    status: number | undefined = undefined;

    constructor(
        injector: Injector,
        private _staffService: StaffServiceProxy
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
                    return this._staffService.getPagedStaffs(
                        this.staffCode,
                        this.staffName,
                        this.staffType,
                        this.orgId,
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
                    title: () => this.l('Mã nhân viên'),
                    valueRef: (row) => row ? row.staffCode : 'staffCode',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Tên nhân viên'),
                    valueRef: (row) => row ? row.staffName : 'staffName',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Tài khoản'),
                    valueRef: (row) => row ? row.username : 'username',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Tổ chức'),
                    valueRef: (row) => row ? row.orgName : 'orgName',
                    allowSort: false
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Loại nhân viên'),
                    valueRef: (row) => {
                        if (!row) return 'staffType';
                        if (row.staffType === 1) return this.l('Nội bộ');
                        if (row.staffType === 2) return this.l('Nhà cung cấp');
                        if (row.staffType === 3) return this.l('Đại lý');
                        return '';
                    },
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Số điện thoại'),
                    valueRef: (row) => row ? row.phone : 'phone',
                    allowSort: true
                },
                {
                    type: TableColumnType.Description,
                    title: () => this.l('Email'),
                    valueRef: (row) => row ? row.email : 'email',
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
                    executeAsync: (row: StaffListDto) => this.openEditModal(row.id)
                },
                {
                    icon: 'fa-solid fa-ban',
                    title: this.l('Ngừng hoạt động'),
                    hide: (row: StaffListDto) => row.status !== 1,
                    executeAsync: (row: StaffListDto) => this.deactivate(row)
                }
            ]
        };
    }

    loadData(): void {
        if (this.staffTable) {
            this.staffTable.goToFirstPageAndReload();
        }
    }

    openCreateModal(): void {
        this.createOrEditStaffModal.show();
    }

    openEditModal(id: number): void {
        this.createOrEditStaffModal.show(id);
    }

    deactivate(row: StaffListDto): void {
        this.message.confirm(
            this.l('Bạn có chắc chắn muốn ngừng hoạt động nhân viên {0}?', row.staffName),
            this.l('Xác nhận'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this._staffService.deactivateStaff(row.id).subscribe(() => {
                        this.notify.success(this.l('Đã ngừng hoạt động nhân viên thành công'));
                        this.loadData();
                    });
                }
            }
        );
    }
}
