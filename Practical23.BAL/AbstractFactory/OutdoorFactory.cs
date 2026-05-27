namespace Practical23.BAL.AbstractFactory;

public class OutdoorFactory : IOutdoorFactory
{
    public IOvertimeCalculator CreateSalesDepartment()
    {
        IFactoryMethod factory = new SalesFactory();

        return factory.CreateCalculator();
    }

    public IOvertimeCalculator CreateOnSiteDepartment()
    {
        IFactoryMethod factory = new OnSiteFactory();

        return factory.CreateCalculator();
    }
}