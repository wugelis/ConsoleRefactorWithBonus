using System;

namespace ConsoleRefactorWithBonus
{
    /// <summary>
    /// 獎金服務介面
    /// </summary>
    public interface IBonusService
    {
        int GetBonusByEmp(TimeSpan dateRange);
    }
}