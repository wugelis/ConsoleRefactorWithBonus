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
    public class Employss
    {
        public Bonus ProjectBonus(TimeSpan dateRange)
        {
            //dateRange.Days.Dump();
            return new Bonus() { BonusNT = dateRange.Days * 20 };
        }
    }

}
