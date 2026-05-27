namespace Practical23.BAL.Services;

public class AbstractFactoryOvertimeService
{
    public decimal Calculate(Department department, int hours)
    {
        IOvertimeCalculator calculator;

        switch (department)
        {
            case Department.IT:

                IIndoorFactory if1 = new IndoorFactory();
                calculator = if1.CreateITDepartment();

                break;

            case Department.HR:

                IIndoorFactory if2 = new IndoorFactory();
                calculator = if2.CreateHRDepartment();

                break;

            case Department.Sales:

                IOutdoorFactory of1 = new OutdoorFactory();
                calculator = of1.CreateSalesDepartment();

                break;

            case Department.OnSite:

                IOutdoorFactory of2 = new OutdoorFactory();
                calculator = of2.CreateOnSiteDepartment();

                break;

            default:
                throw new Exception("Invalid Department");
        }

        return calculator.CalculateOvertime(hours);
    }
}