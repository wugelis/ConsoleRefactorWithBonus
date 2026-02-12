using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ConsoleRefactorWithBonus.Domain.Services;

namespace ConsoleRefactorWithBonus.Tests.MSTest
{
    /// <summary>
    /// BonusService 類別的單元測試
    /// </summary>
    [TestClass]
    public class BonusTests
    {
        private BonusService _bonusService;

        [TestInitialize]
        public void Setup()
        {
            _bonusService = new BonusService();
        }

        /// <summary>
        /// 測試獎金計算 - 1天應該返回20元
        /// </summary>
        [TestMethod]
        public void GetBonusByEmp_OneDayShouldReturn20()
        {
            // Arrange
            TimeSpan oneDay = TimeSpan.FromDays(1);
            int expected = 20;

            // Act
            int actual = _bonusService.GetBonusByEmp(oneDay);

            // Assert
            Assert.AreEqual(expected, actual, "1天的獎金應該是20元");
        }

        /// <summary>
        /// 測試獎金計算 - 30天應該返回600元
        /// </summary>
        [TestMethod]
        public void GetBonusByEmp_ThirtyDaysShouldReturn600()
        {
            // Arrange
            TimeSpan thirtyDays = TimeSpan.FromDays(30);
            int expected = 600;

            // Act
            int actual = _bonusService.GetBonusByEmp(thirtyDays);

            // Assert
            Assert.AreEqual(expected, actual, "30天的獎金應該是600元");
        }

        /// <summary>
        /// 測試獎金計算 - 1個月應該返回當月天數的價格（動態計算天數：比如 2 月只有28天）
        /// </summary>
        [TestMethod]
        public void GetBonusByEmp_FebruaryMonth_ShouldReturnCorrectBonus()
        {
            // Arrange - 測試2024年2月（閏年，29天）
            DateTime start = new DateTime(2024, 2, 1);
            DateTime end = new DateTime(2024, 2, 29);
            TimeSpan februaryDays = end - start + TimeSpan.FromDays(1); // 加1天因為包含起始日
            int expectedDays = 29;
            int expected = expectedDays * 20;

            // Act
            int actual = _bonusService.GetBonusByEmp(februaryDays);

            // Assert
            Assert.AreEqual(expected, actual, $"2024年2月({expectedDays}天)的獎金應該是{expected}元");
        }

        /// <summary>
        /// 測試獎金計算 - 1個月應該返回當月天數的價格（測試非閏年2月）
        /// </summary>
        [TestMethod]
        public void GetBonusByEmp_FebruaryNonLeapYear_ShouldReturn560()
        {
            // Arrange - 測試2023年2月（非閏年，28天）
            DateTime start = new DateTime(2023, 2, 1);
            DateTime end = new DateTime(2023, 2, 28);
            TimeSpan februaryDays = end - start + TimeSpan.FromDays(1); // 加1天因為包含起始日
            int expectedDays = 28;
            int expected = expectedDays * 20;

            // Act
            int actual = _bonusService.GetBonusByEmp(februaryDays);

            // Assert
            Assert.AreEqual(expected, actual, $"2023年2月({expectedDays}天)的獎金應該是{expected}元");
        }

        /// <summary>
        /// 測試獎金計算 - 一年 365 天應該返回 7300 元
        /// </summary>
        [TestMethod]
        public void GetBonusByEmp_OneYear365Days_ShouldReturn7300()
        {
            // Arrange
            TimeSpan oneYear = TimeSpan.FromDays(365);
            int expected = 7300;

            // Act
            int actual = _bonusService.GetBonusByEmp(oneYear);

            // Assert
            Assert.AreEqual(expected, actual, "365天的獎金應該是7300元");
        }

        /// <summary>
        /// 測試獎金計算 - 閏年 366 天應該返回 7320 元
        /// </summary>
        [TestMethod]
        public void GetBonusByEmp_LeapYear366Days_ShouldReturn7320()
        {
            // Arrange
            TimeSpan leapYear = TimeSpan.FromDays(366);
            int expected = 7320;

            // Act
            int actual = _bonusService.GetBonusByEmp(leapYear);

            // Assert
            Assert.AreEqual(expected, actual, "閏年366天的獎金應該是7320元");
        }

        /// <summary>
        /// 測試獎金計算 - 0天應該返回0元（邊界條件測試）
        /// </summary>
        [TestMethod]
        public void GetBonusByEmp_ZeroDays_ShouldReturn0()
        {
            // Arrange
            TimeSpan zeroDays = TimeSpan.Zero;
            int expected = 0;

            // Act
            int actual = _bonusService.GetBonusByEmp(zeroDays);

            // Assert
            Assert.AreEqual(expected, actual, "0天的獎金應該是0元");
        }
    }
}