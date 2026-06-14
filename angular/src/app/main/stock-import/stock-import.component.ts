import { Component, Injector, OnInit, ViewChild } from '@angular/core';
import { Router } from '@angular/router';
import { AppComponentBase } from '@shared/common/app-component-base';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { CommonTableComponent } from '@app/shared/common/common-table/common-table.component';
import {
    BaseSearchRequest,
    TableOption,
    TableColumnType,
    STATUS_BADGE_CLASSES
} from '@app/shared/common/common-table/table.model';
import { ProviderSerialBatchesServiceProxy, RfidCommonLookupServiceProxy, BatchDetailDto } from '@shared/service-proxies/service-proxies';
import { map } from 'rxjs/operators';
import { DateTime } from 'luxon';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { AppConsts } from '@shared/AppConsts';

export class StockImportSearchRequest extends BaseSearchRequest {
    batchCode?: string;
    providerOrg?: number;
    goodsId?: number;
    status?: number;
    fromDate?: string;
    toDate?: string;
}

@Component({
    templateUrl: './stock-import.component.html',
    styleUrls: ['./stock-import.component.css'],
    animations: [appModuleAnimation()]
})
export class StockImportComponent extends AppComponentBase implements OnInit {
    @ViewChild('batchTable') batchTable: CommonTableComponent;
    @ViewChild('detailCardTable') detailCardTable: CommonTableComponent;

    filter = new StockImportSearchRequest();

    // p-calendar bound models (Date objects)
    fromDateModel: Date | null = null;
    toDateModel: Date | null = null;

    providerOptions: Array<{ id: number; name: string }> = [];
    goodsOptions: Array<{ id: number; name: string }> = [];

    statusOptions = [
        { label: 'Nháp',         value: 0 },
        { label: 'Đã xác nhận',  value: 1 },
        { label: 'Đã nhập kho',  value: 2 },
        { label: 'Đã hủy',       value: 3 }
    ];

    // Import modal state
    showImportModal = false;
    importProviderId: number | undefined = undefined;
    importGoodsId: number | undefined = undefined;
    importSelectedFile: File | null = null;
    importLoading = false;
    importSerialRanges: Array<{ id: number; serialFrom: string; serialTo: string; goodsId: number | null; note: string }> = [];
    importSelectedRangeId: number | undefined = undefined;
    importExpiryDate: Date | null = null;
    importStep: 1 | 2 = 1;

    importPreview: {
        totalRows: number;
        serialMin: string;
        serialMax: string;
        hasQuickErrors: boolean;
        quickErrorCount: number;
        sampleRows: Array<{ serial: string; etagNumber: string; hasError: boolean; errorHint: string }>;
    } | null = null;

    showDetailModal = false;
    detailBatch: BatchDetailDto | null = null;
    detailCardStockFilter: number | null = null;

    detailCardTableOptions: TableOption = {
        offset: 300,
        defaultSort: { field: 'serial', order: 1 },
        enableSelection: false,
        hideSttColumn: false,
        disableInitialSearch: true,

        serviceProvider: {
            searchAsync: (req: BaseSearchRequest) => {
                return this._batchesService.getCardsByBatch(
                    this.detailBatch?.batchId,
                    this.detailCardStockFilter ?? undefined,
                    req.sorting,
                    req.skipCount,
                    req.maxResultCount
                ).pipe(
                    map(res => ({
                        totalCount: res.totalCount,
                        pageSize:   req.maxResultCount,
                        pageIndex:  req.skipCount / req.maxResultCount,
                        items:      res.items
                    }))
                );
            }
        },

        mainColumns: [
            {
                type: TableColumnType.Description,
                title: () => this.l('Serial'),
                valueRef: (row) => row ? row.serial : 'serial',
                allowSort: true,
                bold: true,
                width: '160px'
            },
            {
                type: TableColumnType.Description,
                title: () => this.l('EtagNumber'),
                valueRef: (row) => row ? row.etagNumber : 'etagNumber',
                allowSort: false,
                width: '160px'
            },
            {
                type: TableColumnType.Status,
                title: () => this.l('Status'),
                valueRef: () => 'stockStatus',
                align: 'center',
                width: '130px',
                statusMapping: [
                    { key: 1, class: STATUS_BADGE_CLASSES.SUCCESS,   text: 'Trong kho' },
                    { key: 3, class: STATUS_BADGE_CLASSES.PRIMARY,   text: 'Đã phân phối' },
                    { key: 9, class: STATUS_BADGE_CLASSES.SECONDARY, text: 'Đã thu hồi' }
                ]
            },
            {
                type: TableColumnType.Description,
                title: () => this.l('CurrentOrg'),
                valueRef: (row) => row ? row.currentOrgName : 'currentOrgName',
                allowSort: false
            },
            {
                type: TableColumnType.DateTime,
                title: () => this.l('InstockDate'),
                valueRef: () => 'instockAt',
                allowSort: true
            }
        ],
        actions: []
    };

    tableOptions: TableOption = {
        offset: 320,
        defaultSort: { field: 'createdAt', order: -1 },
        enableSelection: false,
        hideSttColumn: false,
        disableInitialSearch: false,

        serviceProvider: {
            searchAsync: (req: BaseSearchRequest) => {
                const startMoment = this.filter.fromDate ? DateTime.fromISO(this.filter.fromDate).startOf('day') : undefined;
                const endMoment   = this.filter.toDate   ? DateTime.fromISO(this.filter.toDate).endOf('day')     : undefined;

                return this._batchesService.getPagedBatches(
                    this.filter.providerOrg,
                    this.filter.goodsId,
                    this.filter.status,
                    startMoment,
                    endMoment,
                    this.filter.batchCode,
                    req.sorting,
                    req.skipCount,
                    req.maxResultCount
                ).pipe(
                    map(res => ({
                        totalCount: res.totalCount,
                        pageSize:   req.maxResultCount,
                        pageIndex:  req.skipCount / req.maxResultCount,
                        items:      res.items
                    }))
                );
            }
        },

        mainColumns: [
            {
                type: TableColumnType.Description,
                title: () => this.l('BatchCode'),
                valueRef: () => 'batchCode',
                allowSort: true,
                width: '150px',
                bold: true,
                maxLength: 30
            },
            {
                type: TableColumnType.Description,
                title: () => this.l('Provider'),
                width: '250px',
                valueRef: () => 'providerName',
                allowSort: false,
                maxLength: 50
            },
            {
                type: TableColumnType.Description,
                title: () => this.l('CardType'),
                valueRef: () => 'goodsName',
                allowSort: false,
                align: 'center'
            },
            {
                type: TableColumnType.Dynamic,
                title: () => this.l('SerialRange'),
                valueRef: (row) => `<small class="text-muted">${row.serialFrom} &rarr; ${row.serialTo}</small>`,
                allowSort: false
            },
            {
                type: TableColumnType.NumberFormatted,
                title: () => this.l('TotalQuantity'),
                valueRef: () => 'totalQuantity',
                allowSort: true,
                align: 'center'
            },
            {
                type: TableColumnType.Status,
                title: () => this.l('Status'),
                valueRef: () => 'status',
                align: 'center',
                statusMapping: [
                    { key: 0, class: STATUS_BADGE_CLASSES.SECONDARY, text: 'Nháp' },
                    { key: 1, class: STATUS_BADGE_CLASSES.PRIMARY,   text: 'Đã xác nhận' },
                    { key: 2, class: STATUS_BADGE_CLASSES.SUCCESS,   text: 'Đã nhập kho' },
                    { key: 3, class: STATUS_BADGE_CLASSES.DANGER,    text: 'Đã hủy' }
                ]
            },
            {
                type: TableColumnType.Description,
                title: () => this.l('CreatedBy'),
                valueRef: () => 'createdByStaffName',
                allowSort: false,
                align: 'center'
            },
            {
                type: TableColumnType.DateTime,
                title: () => this.l('CreatedDate'),
                valueRef: () => 'createdAt',
                allowSort: true
            }
        ],

        actions: [
            {
                icon: 'fa-solid fa-eye',
                title: 'ViewDetail',
                executeAsync: (row) => this.viewDetail(row.id)
            }
        ]
    };

    constructor(
        injector: Injector,
        private _router: Router,
        private _batchesService: ProviderSerialBatchesServiceProxy,
        private _commonLookupService: RfidCommonLookupServiceProxy,
        private _http: HttpClient
    ) {
        super(injector);
    }

    ngOnInit(): void {
        this.initFilterDefaults();
        this.loadLookupOptions();
    }

    // ── Date helpers ────────────────────────────────────────────────────────────

    private formatNativeDate(date: Date): string {
        const y  = date.getFullYear();
        const m  = String(date.getMonth() + 1).padStart(2, '0');
        const d  = String(date.getDate()).padStart(2, '0');
        return `${y}-${m}-${d}`;
    }

    initFilterDefaults(): void {
        const today = new Date();
        this.toDateModel   = today;
        this.filter.toDate = this.formatNativeDate(today);

        const oneMonthAgo = new Date();
        oneMonthAgo.setMonth(today.getMonth() - 1);
        this.fromDateModel   = oneMonthAgo;
        this.filter.fromDate = this.formatNativeDate(oneMonthAgo);
    }

    onFromDateChange(value: Date): void {
        this.filter.fromDate = value ? this.formatNativeDate(value) : undefined;
        this.search();
    }

    onToDateChange(value: Date): void {
        this.filter.toDate = value ? this.formatNativeDate(value) : undefined;
        this.search();
    }

    // ── Lookup ───────────────────────────────────────────────────────────────────

    loadLookupOptions(): void {
        this._commonLookupService.getAllProviders().subscribe(res => {
            this.providerOptions = res.map(o => ({ id: o.id, name: o.orgName }));
        });
        this._commonLookupService.getAllGoods().subscribe(res => {
            this.goodsOptions = res.map(o => ({ id: o.id, name: o.goodsName }));
        });
    }

    // ── Grid actions ─────────────────────────────────────────────────────────────

    search(): void {
        this.batchTable.goToFirstPageAndReload();
    }

    clearFilters(): void {
        this.filter.providerOrg = undefined;
        this.filter.status      = undefined;
        this.filter.goodsId     = undefined;
        this.filter.batchCode   = undefined;
        this.initFilterDefaults();
        this.search();
    }

    createBatch(): void {
        this._router.navigate(['/app/main/stock-import-detail']);
    }

    viewDetail(id: number): void {
        this._batchesService.getBatchDetail(id).subscribe(detail => {
            this.detailBatch = detail;
            this.detailCardStockFilter = null;
            this.showDetailModal = true;
            setTimeout(() => this.detailCardTable?.goToFirstPageAndReload(), 0);
        });
    }

    closeDetailModal(): void {
        this.showDetailModal = false;
        this.detailBatch = null;
    }

    filterDetailCards(stockStatus: number | null): void {
        this.detailCardStockFilter = stockStatus;
        this.detailCardTable?.goToFirstPageAndReload();
    }

    // ── Import modal ─────────────────────────────────────────────────────────────

    openImportModal(): void {
        this.showImportModal         = true;
        this.importStep              = 1;
        this.importPreview           = null;
        this.importProviderId        = undefined;
        this.importGoodsId           = undefined;
        this.importSelectedFile      = null;
        this.importSerialRanges      = [];
        this.importSelectedRangeId   = undefined;
        this.importExpiryDate        = null;
    }

    closeImportModal(): void {
        this.showImportModal = false;
    }

    onImportProviderChange(): void {
        this.importSerialRanges    = [];
        this.importSelectedRangeId = undefined;
        if (!this.importProviderId) return;
        this._batchesService.getProviderSerialRanges(this.importProviderId).subscribe({
            next: (res) => {
                this.importSerialRanges = res.map(r => ({
                    id:         r.id,
                    serialFrom: r.serialFrom,
                    serialTo:   r.serialTo,
                    goodsId:    r.goodsId ?? null,
                    note:       r.note ?? ''
                }));
            },
            error: (err) => console.error('[DEBUG] getProviderSerialRanges error:', err)
        });
    }

    onImportFileSelect(event: any): void {
        this.importSelectedFile = event.target?.files?.[0] ?? null;
        this.importPreview      = null;
    }

    goToPreview(): void {
        if (!this.importSelectedFile) return;

        const reader = new FileReader();
        reader.onload = (e: any) => {
            import('xlsx-js-style').then(XLSX => {
                const wb      = XLSX.read(e.target.result, { type: 'array' });
                const ws      = wb.Sheets[wb.SheetNames[0]];
                const allRows: any[][] = XLSX.utils.sheet_to_json(ws, { header: 1, defval: '' });

                const dataRows = allRows.slice(4).filter(row => {
                    const serial = String(row[0] ?? '').trim();
                    return serial !== '' && !serial.startsWith('Dải') && !serial.startsWith('[');
                });

                const selectedRange = this.importSerialRanges.find(r => r.id === this.importSelectedRangeId);
                const rangeFrom     = selectedRange ? BigInt(selectedRange.serialFrom) : null;
                const rangeTo       = selectedRange ? BigInt(selectedRange.serialTo)   : null;

                const parsed = dataRows.map(row => {
                    const serial     = String(row[0] ?? '').trim();
                    const etagNumber = String(row[1] ?? '').trim();
                    let errorHint    = '';

                    if (!serial)                        errorHint += 'Serial trống; ';
                    else if (!/^\d+$/.test(serial))     errorHint += 'Serial không phải số; ';
                    else if (rangeFrom && rangeTo) {
                        const s = BigInt(serial);
                        if (s < rangeFrom || s > rangeTo) errorHint += 'Serial ngoài dải; ';
                    }
                    if (!etagNumber) errorHint += 'EtagNumber trống; ';

                    return { serial, etagNumber, hasError: errorHint.length > 0, errorHint: errorHint.trim() };
                });

                const serials = parsed.filter(r => /^\d+$/.test(r.serial)).map(r => BigInt(r.serial));

                this.importPreview = {
                    totalRows:       parsed.length,
                    serialMin:       serials.length ? serials.reduce((a, b) => a < b ? a : b).toString() : '—',
                    serialMax:       serials.length ? serials.reduce((a, b) => a > b ? a : b).toString() : '—',
                    hasQuickErrors:  parsed.some(r => r.hasError),
                    quickErrorCount: parsed.filter(r => r.hasError).length,
                    sampleRows:      parsed.slice(0, 5)
                };

                this.importStep = 2;
            });
        };
        reader.readAsArrayBuffer(this.importSelectedFile);
    }

    backToStep1(): void {
        this.importStep    = 1;
        this.importPreview = null;
    }

    downloadTemplate(): void {
        import('xlsx-js-style').then(XLSX => {
            const selectedRange  = this.importSerialRanges.find(r => r.id === this.importSelectedRangeId);
            const serialFromNum  = selectedRange ? BigInt(selectedRange.serialFrom) : BigInt(1000000001);
            const rangeHint      = selectedRange
                ? `Dải cho phép: ${selectedRange.serialFrom} → ${selectedRange.serialTo}`
                : 'Chưa chọn dải số serial';

            const exampleEtag1   = 'ETAG' + String(Number(serialFromNum) % 10000000).padStart(7, '0');
            const exampleEtag2   = 'ETAG' + String((Number(serialFromNum) + 1) % 10000000).padStart(7, '0');
            const exampleSerial1 = String(serialFromNum);
            const exampleSerial2 = String(serialFromNum + BigInt(1));

            const aoa = [
                ['Serial', 'Etag', 'Kết quả kiểm tra file (không nhập)'],
                [rangeHint, '', ''],
                [exampleSerial1, exampleEtag1, 'Xin đừng sửa gì ở cột này'],
                [exampleSerial2, exampleEtag2, 'Xin đừng sửa gì ở cột này, thêm giữ liệu ở các hàng phía dưới'],
            ];

            const ws = XLSX.utils.aoa_to_sheet(aoa);
            ws['!merges'] = [{ s: { r: 1, c: 0 }, e: { r: 1, c: 2 } }];
            ws['!cols']   = [{ wch: 20 }, { wch: 24 }, { wch: 70 }];
            ws['!rows']   = [{ hpt: 22 }, { hpt: 32 }, { hpt: 20 }, { hpt: 20 }];

            const headerStyle = {
                font:      { bold: true, color: { rgb: 'FFFFFF' }, sz: 11 },
                fill:      { patternType: 'solid', fgColor: { rgb: '1F4E79' } },
                alignment: { horizontal: 'center', vertical: 'center', wrapText: true },
                border:    { top: { style: 'thin', color: { rgb: 'BFBFBF' } }, bottom: { style: 'thin', color: { rgb: 'BFBFBF' } }, left: { style: 'thin', color: { rgb: 'BFBFBF' } }, right: { style: 'thin', color: { rgb: 'BFBFBF' } } }
            };
            const infoStyle = {
                font:      { italic: true, color: { rgb: '7F6000' }, sz: 10 },
                fill:      { patternType: 'solid', fgColor: { rgb: 'FFF2CC' } },
                alignment: { horizontal: 'left', vertical: 'center', wrapText: true },
                border:    { top: { style: 'thin', color: { rgb: 'F0C000' } }, bottom: { style: 'thin', color: { rgb: 'F0C000' } }, left: { style: 'thin', color: { rgb: 'F0C000' } }, right: { style: 'thin', color: { rgb: 'F0C000' } } }
            };
            const exampleStyle = {
                font:      { italic: true, color: { rgb: '595959' }, sz: 10 },
                fill:      { patternType: 'solid', fgColor: { rgb: 'F2F2F2' } },
                alignment: { horizontal: 'left', vertical: 'center', wrapText: false },
                border:    { top: { style: 'thin', color: { rgb: 'BFBFBF' } }, bottom: { style: 'thin', color: { rgb: 'BFBFBF' } }, left: { style: 'thin', color: { rgb: 'BFBFBF' } }, right: { style: 'thin', color: { rgb: 'BFBFBF' } } }
            };

            ['A1', 'B1', 'C1'].forEach(ref => { if (ws[ref]) ws[ref].s = headerStyle; });
            if (ws['A2']) ws['A2'].s = infoStyle;
            ['A3', 'B3', 'C3', 'A4', 'B4', 'C4'].forEach(ref => { if (ws[ref]) ws[ref].s = exampleStyle; });

            const wb = XLSX.utils.book_new();
            XLSX.utils.book_append_sheet(wb, ws, 'Import');
            XLSX.writeFile(wb, 'batch-import-template.xlsx', { cellStyles: true });
        });
    }

    submitImport(): void {
        if (!this.importProviderId || !this.importGoodsId || !this.importSelectedRangeId || !this.importSelectedFile) {
            abp.message.warn('Vui lòng chọn nhà cung cấp, dải serial, loại thẻ và file import.');
            return;
        }

        this.importLoading = true;
        const formData = new FormData();
        formData.append('providerOrgId',   String(this.importProviderId));
        formData.append('goodsId',         String(this.importGoodsId));
        formData.append('serialRangeId',   String(this.importSelectedRangeId));
        if (this.importExpiryDate) {
            formData.append('expiryDate', this.formatNativeDate(this.importExpiryDate));
        } else {
            console.warn('[submitImport] importExpiryDate is null - expiryDate not appended');
        }
        formData.append('createdByStaffId', '0');
        formData.append('file',            this.importSelectedFile);

        const token   = abp.auth.getToken();
        const headers = new HttpHeaders({ Authorization: `Bearer ${token}` });
        const url     = AppConsts.remoteServiceBaseUrl + '/api/batch/import-excel';

        this._http.post(url, formData, { headers, observe: 'response', responseType: 'blob' }).subscribe({
            next: (response) => {
                this.importLoading = false;
                const contentType  = response.headers.get('content-type') ?? '';
                if (contentType.includes('spreadsheetml')) {
                    const blob = new Blob([response.body], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                    const url  = window.URL.createObjectURL(blob);
                    const a    = document.createElement('a');
                    a.href     = url;
                    a.download = 'import-batch-errors.xlsx';
                    a.click();
                    window.URL.revokeObjectURL(url);
                    abp.message.warn('File có lỗi. Vui lòng kiểm tra file đã tải về.');
                } else {
                    const reader = new FileReader();
                    reader.onload = () => {
                        try {
                            const res       = JSON.parse(reader.result as string);
                            const resultDto = res.result;
                            if (resultDto && resultDto.success === false) {
                                this.notify.warn(resultDto.message || 'File import không có dữ liệu hoặc không đúng định dạng.', 'Cảnh báo');
                            } else {
                                this.notify.success('Import thành công');
                                this.closeImportModal();
                                this.search();
                            }
                        } catch (e) {
                            this.notify.success('Import thành công!', 'Thành công');
                            this.closeImportModal();
                            this.search();
                        }
                    };
                    reader.readAsText(response.body);
                }
            },
            error: () => {
                this.importLoading = false;
                abp.message.error('Có lỗi xảy ra khi import. Vui lòng thử lại.');
            }
        });
    }
}
