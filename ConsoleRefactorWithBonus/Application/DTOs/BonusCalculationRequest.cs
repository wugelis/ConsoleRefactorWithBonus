using System;

namespace ConsoleRefactorWithBonus.Application.DTOs
{
    /// <summary>
    /// 獎金計算請求 DTO
    /// </summary>
    public class BonusCalculationRequest
    {
        /// <summary>
        /// 開始日期
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// 結束日期
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// 員工識別碼 (可選)
        /// </summary>
        public string EmployeeId { get; set; }
    }
}