namespace Practical23.BAL.Interfaces;

public interface IIndoorFactory
{
    IOvertimeCalculator CreateITDepartment();

    IOvertimeCalculator CreateHRDepartment();
}