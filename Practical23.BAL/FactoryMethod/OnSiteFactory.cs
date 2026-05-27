namespace Practical23.BAL.FactoryMethod;

public class OnSiteFactory : IFactoryMethod
{
    public IOvertimeCalculator CreateCalculator()
    {
        return new OnSiteOtCalculator();
    }
}