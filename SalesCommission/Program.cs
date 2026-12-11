// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedValue = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedValue < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedValue > grossSales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (monthlyTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}

if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossSales - returnedValue;
    decimal achievement = netSales / monthlyTarget * 100;

    decimal commissionRate = 0m;
    if (achievement >= 150)
    {
        commissionRate = 0.08m;
    }
    else if (achievement >= 100)
    {
        commissionRate = 0.05m;
    }
    else if (achievement >= 50)
    {
        commissionRate = 0.02m;
    }
    decimal originalCommission = netSales * commissionRate;
    decimal returnRate = 0m;
    if (grossSales > 0)
    {
        returnRate = returnedValue / grossSales * 100;
    }
    decimal commissionDeduction = 0m;
    if (returnRate > 10)
    {
        commissionDeduction = originalCommission * 0.5m;
    }
    decimal finalCommission = originalCommission - commissionDeduction;

    decimal performanceBonus = 0m;
    if (achievement >= 150 && returnRate <= 5)
    {
        performanceBonus = 3000m;
    }
    decimal finalCompensation = basicSalary + finalCommission + performanceBonus;
        string performanceStatus = "Needs Improvement";
    if (achievement >= 150)
    {
        performanceStatus = "Outstanding";
    }
    else if (achievement >= 100)
    {
        performanceStatus = "Target Achieved";
    }
    else if (achievement >= 50)
    {
        performanceStatus = "Below Target";
    }
    Console.WriteLine($"Performance Status    : {performanceStatus}");

    Console.WriteLine("MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine("==================================================");
    Console.WriteLine("SALES REPORT");
    Console.WriteLine("==================================================");
    Console.WriteLine($"Employee Name         : {employeeName}");
    Console.WriteLine($"Basic Salary          : {basicSalary:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Gross Sales           : {grossSales:N2} EGP");
    Console.WriteLine($"Returned Products     : {returnedValue:N2} EGP");
    Console.WriteLine($"Net Sales             : {netSales:N2} EGP");
    Console.WriteLine($"Monthly Target        : {monthlyTarget:N2} EGP");
    Console.WriteLine($"Target Achievement    : {achievement:N2}%");
    Console.WriteLine($"Return Rate           : {returnRate:N2}%");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Commission Rate       : {commissionRate * 100:N0}%");
    Console.WriteLine($"Original Commission   : {originalCommission:N2} EGP");
    Console.WriteLine($"Commission Deduction  : {commissionDeduction:N2} EGP");
    Console.WriteLine($"Final Commission      : {finalCommission:N2} EGP");
    Console.WriteLine($"Performance Bonus     : {performanceBonus:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Final Compensation    : {finalCompensation:N2} EGP");
    Console.WriteLine("==================================================");
}
else
{
    Console.WriteLine(errorMessage);
}