namespace Practical23.BAL.OvertimeCalculators;

public class HROtCalculator : IOvertimeCalculator
{
    public decimal CalculateOvertime(int hours)
    {
        return hours * 150;
    }
}