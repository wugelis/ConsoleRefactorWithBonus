using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleRefactorWithBonus
{
    /// <summary>
    /// 員工資料類別
    /// </summary>
    public class Employee
    {
        private readonly IBonusService _bonusService;

        public Employee()
        {
            _bonusService = new Bonus();
        }

        public int ProjectBonus(TimeSpan dateRange)
        {
            return _bonusService.GetBonusByEmp(dateRange);
        }
    }
}
