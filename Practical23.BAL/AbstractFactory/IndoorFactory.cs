namespace Practical23.BAL.AbstractFactory;

public class IndoorFactory : IIndoorFactory
{
    public IOvertimeCalculator CreateITDepartment()
    {
        IFactoryMethod f = new ITFactory();
        return f.CreateCalculator();
    }

    public IOvertimeCalculator CreateHRDepartment()
    {
        IFactoryMethod f = new HRFactory();

        return f.CreateCalculator();
    }
}