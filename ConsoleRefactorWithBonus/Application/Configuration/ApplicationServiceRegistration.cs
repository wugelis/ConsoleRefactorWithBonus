using ConsoleRefactorWithBonus.Application.Interfaces;
using ConsoleRefactorWithBonus.Application.Services;
using ConsoleRefactorWithBonus.Infrastructure.DependencyInjection;

namespace ConsoleRefactorWithBonus.Application.Configuration
{
    /// <summary>
    /// 應用層服務註冊
    /// </summary>
    public static class ApplicationServiceRegistration
    {
        /// <summary>
        /// 註冊應用層服務
        /// </summary>
        /// <param name="container">服務容器</param>
        public static void RegisterApplicationServices(this ServiceContainer container)
        {
            // 註冊應用服務
            container.RegisterTransient<IEmployeeApplicationService>(() => 
                new EmployeeApplicationService(container.Resolve<ConsoleRefactorWithBonus.Domain.Services.IBonusService>())
            );
        }
    }
}