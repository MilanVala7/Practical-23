namespace Practical23.BAL.OvertimeCalculators;

public class SalesOtCalculator : IOvertimeCalculator
{
    public decimal CalculateOvertime(int hours)
    {
        return hours * 100;
    }
}