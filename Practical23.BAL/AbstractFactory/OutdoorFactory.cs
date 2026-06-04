namespace Practical23.BAL.AbstractFactory;

public class OutdoorFactory : IOutdoorFactory
{
    public IOvertimeCalculator CreateSalesDepartment()
    {
        IFactoryMethod f = new SalesFactory();

        return f.CreateCalculator();
    }

    public IOvertimeCalculator CreateOnSiteDepartment()
    {
        IFactoryMethod f = new OnSiteFactory();

        return f.CreateCalculator();
    }
}