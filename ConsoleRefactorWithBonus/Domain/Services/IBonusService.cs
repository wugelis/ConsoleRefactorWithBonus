using System;

namespace ConsoleRefactorWithBonus.Domain.Services
{
    /// <summary>
    /// 獎金服務介面 - Domain Service Interface
    /// </summary>
    public interface IBonusService
    {
        /// <summary>
        /// 依員工取得獎金
        /// </summary>
        /// <param name="dateRange">工作日期範圍</param>
        /// <returns>獎金金額</returns>
        int GetBonusByEmp(TimeSpan dateRange);
    }
}