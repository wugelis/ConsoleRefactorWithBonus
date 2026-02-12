# 員工獎金配發系統

## 系統概述

本系統旨在協助企業根據員工的績效評估結果，建立自定義的獎金計算公式並分配年度獎金。

系統將根據預設的獎金分配規則，確保公平且透明的獎金發放流程。

## 程式設計規格

1 獎金計算的 Sequence Diagram
```mermaid
sequenceDiagram
    participant Main as Program.Main()
    participant Employee as Employee
    participant IBonusService as IBonusService
    participant Bonus as Bonus

    Note over Main: 建立時間範圍 (2026/1/1 - 2026/2/1)
    Main->>+Employee: new Employee()
    Employee->>+Bonus: new Bonus() (實作 IBonusService)
    Employee-->>-Main: employee 物件
    
    Main->>+Employee: ProjectBonus(timeRange)
    Employee->>+IBonusService: GetBonusByEmp(timeRange)
    Note over IBonusService,Bonus: 計算獎金：天數 × 20
    IBonusService->>+Bonus: dateRange.Days * 20
    Bonus-->>-IBonusService: 計算結果 (31 * 20 = 620)
    IBonusService-->>-Employee: 620
    Employee-->>-Main: 620
    
    Main->>Main: Console.WriteLine("我的獎金為=620")
    Main->>Main: Console.ReadLine()
```