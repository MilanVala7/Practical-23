namespace Practical23.API.Mappings;

public class EmployeeMappingProfile : Profile
{
    public EmployeeMappingProfile()
    {
        CreateMap<CreateEmployeeDto, Employee>();

        CreateMap<UpdateEmployeeDto, Employee>();

        CreateMap<Employee, EmployeeResDto>()
                .ForMember(dest => dest.DepartmentName,
                           opt => opt.MapFrom(src => src.DepartmentId.ToString()));
    }
}