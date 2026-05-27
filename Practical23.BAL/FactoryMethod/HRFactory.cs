namespace Practical23.BAL.FactoryMethod;

public class HRFactory : IFactoryMethod
{
    public IOvertimeCalculator CreateCalculator()
    {
        return new HROtCalculator();
    }
}