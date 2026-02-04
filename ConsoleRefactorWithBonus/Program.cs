using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleRefactorWithBonus
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employss employee = new Employss();
            TimeSpan timeRange = new DateTime(2026, 2, 1) - new DateTime(2026, 1, 1);

            Bonus myBonus = employee.ProjectBonus(timeRange);
            Console.WriteLine($"我的獎金為={myBonus.BonusNT}");
            Console.ReadLine();
        }
    }
}
