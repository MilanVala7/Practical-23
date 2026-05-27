namespace Practical23.BAL.Services;

public class FactoryOvertimeService
{
    public decimal Calculate(Department department, int hours)
    {
        IFactoryMethod factory = department switch
        {
            Department.IT => new ITFactory(),

            Department.HR => new HRFactory(),

            Department.Sales => new SalesFactory(),

            Department.OnSite => new OnSiteFactory(),

            _ => throw new Exception("Invalid Department")
        };

        var calculator = factory.CreateCalculator();

        return calculator.CalculateOvertime(hours);
    }
}