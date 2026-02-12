using System;
using ConsoleRefactorWithBonus.Application.DTOs;
using ConsoleRefactorWithBonus.Application.Interfaces;

namespace ConsoleRefactorWithBonus.Application.Services
{
    /// <summary>
    /// 員工應用服務實作
    /// </summary>
    public class EmployeeApplicationService : IEmployeeApplicationService
    {
        private readonly ConsoleRefactorWithBonus.Domain.Services.IBonusService _bonusService;

        public EmployeeApplicationService(ConsoleRefactorWithBonus.Domain.Services.IBonusService bonusService)
        {
            _bonusService = bonusService ?? throw new ArgumentNullException(nameof(bonusService));
        }

        /// <summary>
        /// 計算員工獎金
        /// </summary>
        /// <param name="request">獎金計算請求</param>
        /// <returns>獎金計算回應</returns>
        public BonusCalculationResponse CalculateBonus(BonusCalculationRequest request)
        {
            try
            {
                // 驗證輸入參數
                if (request == null)
                {
                    return BonusCalculationResponse.Failure(null, "請求參數不能為空");
                }

                if (request.EndDate <= request.StartDate)
                {
                    return BonusCalculationResponse.Failure(request.EmployeeId, "結束日期必須大於開始日期");
                }

                // 計算日期範圍
                TimeSpan dateRange = request.EndDate - request.StartDate;
                int daysWorked = dateRange.Days;

                // 建立員工領域物件並計算獎金
                var employee = new ConsoleRefactorWithBonus.Domain.Entities.Employee(_bonusService);
                int bonusAmount = employee.ProjectBonus(dateRange);

                // 回傳成功結果
                return BonusCalculationResponse.Success(
                    request.EmployeeId ?? "Unknown", 
                    bonusAmount, 
                    daysWorked
                );
            }
            catch (Exception ex)
            {
                return BonusCalculationResponse.Failure(
                    request?.EmployeeId, 
                    $"計算獎金時發生錯誤: {ex.Message}"
                );
            }
        }
    }
}