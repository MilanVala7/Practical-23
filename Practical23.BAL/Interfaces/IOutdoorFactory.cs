namespace Practical23.BAL.Interfaces;

public interface IOutdoorFactory
{
    IOvertimeCalculator CreateSalesDepartment();

    IOvertimeCalculator CreateOnSiteDepartment();
}