using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MEFOBASE.MultiTenancy.HostDashboard.Dto;

namespace MEFOBASE.MultiTenancy.HostDashboard
{
    public interface IIncomeStatisticsService
    {
        Task<List<IncomeStastistic>> GetIncomeStatisticsData(DateTime startDate, DateTime endDate,
            ChartDateInterval dateInterval);
    }
}