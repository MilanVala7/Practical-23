namespace Practical23.BAL.OvertimeCalculators;

public class ITOtCalculator : IOvertimeCalculator
{
    public decimal CalculateOvertime(int hours)
    {
        return hours * 200;
    }
}