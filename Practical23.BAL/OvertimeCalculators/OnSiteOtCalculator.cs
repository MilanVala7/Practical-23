namespace Practical23.BAL.OvertimeCalculators;

public class OnSiteOtCalculator : IOvertimeCalculator
{
    public decimal CalculateOvertime(int hours)
    {
        return hours * 250;
    }
}