using System;
using ConsoleRefactorWithBonus.Application.Configuration;
using ConsoleRefactorWithBonus.Application.DTOs;
using ConsoleRefactorWithBonus.Application.Interfaces;
using ConsoleRefactorWithBonus.Infrastructure.Configuration;
using ConsoleRefactorWithBonus.Infrastructure.DependencyInjection;

namespace ConsoleRefactorWithBonus
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // 建立並配置依賴注入容器
                var serviceContainer = new ServiceContainer();
                
                // 註冊基礎設施層服務
                serviceContainer.RegisterInfrastructureServices();
                
                // 註冊應用層服務
                serviceContainer.RegisterApplicationServices();

                // 解析應用服務
                var employeeAppService = serviceContainer.Resolve<IEmployeeApplicationService>();

                // 建立獎金計算請求
                var request = new BonusCalculationRequest
                {
                    EmployeeId = "EMP001",
                    StartDate = new DateTime(2026, 1, 1),
                    EndDate = new DateTime(2026, 2, 1)
                };

                // 執行獎金計算
                var response = employeeAppService.CalculateBonus(request);

                // 顯示結果
                if (response.IsSuccess)
                {
                    Console.WriteLine($"=== 獎金計算結果 ===");
                    Console.WriteLine($"員工編號: {response.EmployeeId}");
                    Console.WriteLine($"工作天數: {response.DaysWorked} 天");
                    Console.WriteLine($"獎金金額: {response.BonusAmount} 元");
                    Console.WriteLine($"計算日期: {response.CalculationDate:yyyy-MM-dd HH:mm:ss}");
                    Console.WriteLine($"我的獎金為={response.BonusAmount}");
                }
                else
                {
                    Console.WriteLine($"獎金計算失敗: {response.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"程式執行發生錯誤: {ex.Message}");
                Console.WriteLine($"詳細錯誤: {ex}");
            }
            
            Console.WriteLine("\n按任意鍵結束程式...");
            Console.ReadLine();
        }
    }
}
