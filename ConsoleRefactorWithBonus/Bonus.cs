using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleRefactorWithBonus
{
    /// <summary>
    /// 獎金類別
    /// </summary>
    public class Bonus : IBonusService
    {
        public int BonusNT
        {
            get;
            set;
        }

        public int GetBonusByEmp(TimeSpan dateRange)
        {
            return dateRange.Days * 20;
        }
    }
}
