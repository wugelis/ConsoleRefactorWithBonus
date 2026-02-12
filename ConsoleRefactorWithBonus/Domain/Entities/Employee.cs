using System;

namespace ConsoleRefactorWithBonus.Domain.Entities
{
    /// <summary>
    /// 員工資料類別 - Domain Entity
    /// </summary>
    public class Employee
    {
        private readonly Domain.Services.IBonusService _bonusService;

        public Employee(Domain.Services.IBonusService bonusService)
        {
            _bonusService = bonusService;
        }

        /// <summary>
        /// 計算專案獎金
        /// </summary>
        /// <param name="dateRange">日期範圍</param>
        /// <returns>獎金金額</returns>
        public int ProjectBonus(TimeSpan dateRange)
        {
            return _bonusService.GetBonusByEmp(dateRange);
        }
    }
}