import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';

interface Option { label: string; value: any; }

@Component({
  selector: 'app-time-filter',
  templateUrl: './time-filter.component.html',
  styleUrls: ['./time-filter.component.css']
})
export class TimeFilterComponent extends AppComponentBase implements OnInit {
  @Output() timeFilterChange = new EventEmitter<any>();

  timeTypes: Option[] = [
    { label: this.l('SelectDay'), value: 'day' },
    { label: this.l('SelectWeek'), value: 'week' },
    { label: this.l('SelectMonthYear'), value: 'monthYear' },
    { label: this.l('ChooseTimeRange'), value: 'custom' }
  ];
  selectedTimeType = 'custom';

  // Ngày
  selectedDate: Date | null = null;

  // Tuần: monthYear value là "YYYY-MM"
  monthYearOptions: Option[] = [];
  selectedMonthYearForWeek: string | null = null;

  weekOptions: Option[] = [];
  selectedWeek: number | null = null;

  // Tháng & năm (p-calendar view="month")
  selectedMonthYear: Date | null = null;

  // Tùy chỉnh (range)
  selectedRange: Date[] | null = null ; // start date, end date

  // send start date, end date to parent component
  sendTimeToParent() {
    this.timeFilterChange.emit(this.getFilter());
  }
  ngOnInit() {
    this.generateMonthYearOptions(1, 1); // ví dụ 1 năm trước -> 1 năm sau
    const now = new Date();
    this.selectedMonthYearForWeek = `${now.getFullYear()}-${(now.getMonth()+1).toString().padStart(2,'0')}`;
    this.generateWeekOptionsFromMonthYear(this.selectedMonthYearForWeek);
    
    // default selectedRange
    this.selectedRange = [
      new Date(now.getFullYear(), now.getMonth(), 1),
      new Date(now.getFullYear(), now.getMonth()+1, 1)
    ];

    // send emit default selectedRange
    this.timeFilterChange.emit(this.getFilter());
  }

  generateMonthYearOptions(yearsBack = 1, yearsForward = 1) {
    const currentYear = new Date().getFullYear();
    this.monthYearOptions = [];
    for (let y = currentYear - yearsBack; y <= currentYear + yearsForward; y++) {
      for (let m = 1; m <= 12; m++) {
        const mm = m.toString().padStart(2, '0');
        this.monthYearOptions.push({
          label: `${mm}/${y}`,
          value: `${y}-${mm}`
        });
      }
    }
  }

  // Sinh tuần dựa trên monthYear string "YYYY-MM"
  generateWeekOptionsFromMonthYear(monthYear: string | null) {
    this.weekOptions = [];
    this.selectedWeek = null;
    if (!monthYear) return;

    const [yStr, mStr] = monthYear.split('-');
    const year = parseInt(yStr, 10);
    const month = parseInt(mStr, 10);

    const firstDay = new Date(year, month - 1, 1);
    const lastDay = new Date(year, month, 0);
    let week = 1;
    let currentStart = new Date(firstDay);

    while (currentStart <= lastDay) {
      const start = new Date(currentStart);
      const end = new Date(start);
      end.setDate(start.getDate() + 6);
      if (end > lastDay) end.setDate(lastDay.getDate());

      const label = `${this.l('SelectWeek')} ${week}: ${start.getDate()}/${mStr} - ${end.getDate()}/${mStr}`;
      this.weekOptions.push({ label, value: week });

      // next week
      currentStart = new Date(currentStart);
      currentStart.setDate(currentStart.getDate() + 7);
      week++;
    }

    if (this.weekOptions.length) {
      this.selectedWeek = this.weekOptions[0].value;
    }
  }

  onMonthYearChange(newValue: string) {
    this.selectedMonthYearForWeek = newValue;
    this.generateWeekOptionsFromMonthYear(newValue);
    // console.log('selectedMonthYearForWeek=', this.selectedMonthYearForWeek, 'weekOptions=', this.weekOptions);
  }

  // Trả về start/end Date của tuần đã chọn
  getWeekRange(weekNumber: number | null) {
    if (!this.selectedMonthYearForWeek || !weekNumber) return null;
    const [yStr, mStr] = this.selectedMonthYearForWeek.split('-');
    const year = parseInt(yStr, 10);
    const month = parseInt(mStr, 10);

    const firstDay = new Date(year, month - 1, 1);
    const startDate = new Date(firstDay);
    startDate.setDate(firstDay.getDate() + (weekNumber - 1) * 7);
    const lastDay = new Date(year, month, 0);

    const endDate = new Date(startDate);
    endDate.setDate(startDate.getDate() + 6);
    if (endDate > lastDay) endDate.setDate(lastDay.getDate());

    return { startDate, endDate };
  }

  getFilter() {
    switch (this.selectedTimeType) {
      case 'day':
        return { type: 'day', date: this.selectedDate };
      case 'week': {
        const range = this.getWeekRange(this.selectedWeek);
        return {
          type: 'week',
          monthYear: this.selectedMonthYearForWeek,
          week: this.selectedWeek,
          start: range?.startDate ?? null,
          end: range?.endDate ?? null
        };
      }
      case 'monthYear':
        const { start, end } = this.getStartAndEndOfMonth(this.selectedMonthYear);
        return { type: 'monthYear', date: this.selectedMonthYear, start: start, end: end };
      case 'custom':
        return { type: 'custom', range: this.selectedRange, start: this.selectedRange[0], end: this.selectedRange[1] };
      default:
        return null;
    }
  }

  getStartAndEndOfMonth(date: Date): { start: Date; end: Date } {
    const startOfMonth = new Date(date.getFullYear(), date.getMonth(), 1);
    const endOfMonth = new Date(date.getFullYear(), date.getMonth() + 1, 0);

    return {
        start: startOfMonth,
        end: endOfMonth,
    };
  }

}

