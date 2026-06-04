namespace Practical23.API.Mappings;

public class EmployeeMappingProfile : Profile
{
    public EmployeeMappingProfile()
    {
        CreateMap<CreateEmployeeDto, Employee>();

        CreateMap<UpdateEmployeeDto, Employee>();

        CreateMap<Employee, EmpResDto>()
                .ForMember(dest => dest.DepartmentName,
                           opt => opt.MapFrom(src => src.DepartmentId.ToString()));
    }
}