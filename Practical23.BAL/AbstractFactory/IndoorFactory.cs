namespace Practical23.BAL.AbstractFactory;

public class IndoorFactory : IIndoorFactory
{
    public IOvertimeCalculator CreateITDepartment()
    {
        IFactoryMethod factory = new ITFactory();

        return factory.CreateCalculator();
    }

    public IOvertimeCalculator CreateHRDepartment()
    {
        IFactoryMethod factory = new HRFactory();

        return factory.CreateCalculator();
    }
}