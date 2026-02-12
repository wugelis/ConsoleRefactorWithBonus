using System;
using ConsoleRefactorWithBonus.Domain.Services;

namespace ConsoleRefactorWithBonus.Domain.Services
{
    /// <summary>
    /// 獎金類別 - Domain Service Implementation
    /// </summary>
    public class BonusService : IBonusService
    {
        /// <summary>
        /// 獎金新台幣金額
        /// </summary>
        public int BonusNT { get; set; }

        /// <summary>
        /// 依員工取得獎金 - 每天20元
        /// </summary>
        /// <param name="dateRange">工作日期範圍</param>
        /// <returns>獎金金額</returns>
        public int GetBonusByEmp(TimeSpan dateRange)
        {
            return dateRange.Days * 20;
        }
    }
}