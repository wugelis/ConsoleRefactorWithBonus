using ConsoleRefactorWithBonus.Domain.Services;
using ConsoleRefactorWithBonus.Infrastructure.DependencyInjection;

namespace ConsoleRefactorWithBonus.Infrastructure.Configuration
{
    /// <summary>
    /// 基礎設施層服務註冊
    /// </summary>
    public static class InfrastructureServiceRegistration
    {
        /// <summary>
        /// 註冊基礎設施層服務
        /// </summary>
        /// <param name="container">服務容器</param>
        public static void RegisterInfrastructureServices(this ServiceContainer container)
        {
            // 註冊領域服務實作 - 使用正確的介面
            container.RegisterTransient<ConsoleRefactorWithBonus.Domain.Services.IBonusService, BonusService>();
        }
    }
}