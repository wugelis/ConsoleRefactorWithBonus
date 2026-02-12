using ConsoleRefactorWithBonus.Application.DTOs;

namespace ConsoleRefactorWithBonus.Application.Interfaces
{
    /// <summary>
    /// 員工應用服務介面
    /// </summary>
    public interface IEmployeeApplicationService
    {
        /// <summary>
        /// 計算員工獎金
        /// </summary>
        /// <param name="request">獎金計算請求</param>
        /// <returns>獎金計算回應</returns>
        BonusCalculationResponse CalculateBonus(BonusCalculationRequest request);
    }
}