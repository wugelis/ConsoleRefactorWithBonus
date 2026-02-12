using System;

namespace ConsoleRefactorWithBonus.Application.DTOs
{
    /// <summary>
    /// 獎金計算回應 DTO
    /// </summary>
    public class BonusCalculationResponse
    {
        /// <summary>
        /// 員工識別碼
        /// </summary>
        public string EmployeeId { get; set; }

        /// <summary>
        /// 獎金金額
        /// </summary>
        public int BonusAmount { get; set; }

        /// <summary>
        /// 計算日期範圍 (天數)
        /// </summary>
        public int DaysWorked { get; set; }

        /// <summary>
        /// 計算日期
        /// </summary>
        public DateTime CalculationDate { get; set; }

        /// <summary>
        /// 是否計算成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 錯誤訊息 (如果有)
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// 建立成功回應
        /// </summary>
        public static BonusCalculationResponse Success(string employeeId, int bonusAmount, int daysWorked)
        {
            return new BonusCalculationResponse
            {
                EmployeeId = employeeId,
                BonusAmount = bonusAmount,
                DaysWorked = daysWorked,
                CalculationDate = DateTime.Now,
                IsSuccess = true,
                ErrorMessage = null
            };
        }

        /// <summary>
        /// 建立失敗回應
        /// </summary>
        public static BonusCalculationResponse Failure(string employeeId, string errorMessage)
        {
            return new BonusCalculationResponse
            {
                EmployeeId = employeeId,
                BonusAmount = 0,
                DaysWorked = 0,
                CalculationDate = DateTime.Now,
                IsSuccess = false,
                ErrorMessage = errorMessage
            };
        }
    }
}