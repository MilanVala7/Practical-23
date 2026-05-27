namespace Practical23.BAL.FactoryMethod;

public class ITFactory : IFactoryMethod
{
    public IOvertimeCalculator CreateCalculator()
    {
        return new ITOtCalculator();
    }
}