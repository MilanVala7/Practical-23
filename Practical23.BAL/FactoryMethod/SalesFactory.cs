namespace Practical23.BAL.FactoryMethod;

public class SalesFactory : IFactoryMethod
{
    public IOvertimeCalculator CreateCalculator()
    {
        return new SalesOtCalculator();
    }
}